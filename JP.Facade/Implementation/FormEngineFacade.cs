using JP.DataAccess.Interface;
using JP.Entities.Enums;
using JP.Entities.Forms;
using JP.Entities.ValueObjects;
using JP.Facade.Common;
using JP.Facade.Interface;

namespace JP.Facade.Implementation;

public sealed class FormEngineFacade : IFormEngineFacade
{
    private readonly IUnitOfWork _uow;

    public FormEngineFacade(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<FacadeResult<FormRun>> QueueFormRunAsync(
        Guid userId,
        Guid applicationId,
        string url,
        DateOnly userLocalDay,
        int dailyFormCap = 20,
        CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(userId, nameof(userId))
            .NotEmpty(applicationId, nameof(applicationId))
            .ValidHttpUrl(url, nameof(url), required: true);

        if (v.HasErrors)
            return v.ToResult<FormRun>(null!);

        if (Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
            uri.Host.EndsWith("linkedin.com", StringComparison.OrdinalIgnoreCase))
        {
            return FacadeResult<FormRun>.Failure(
                FacadeErrorCode.Forbidden,
                "Automated form filling is disabled for LinkedIn postings to protect your account.");
        }

        var app = await _uow.Applications.GetDetailsAsync(userId, applicationId, cancellationToken);
        if (app is null)
            return FacadeResult<FormRun>.Failure(FacadeErrorCode.NotFound, "Application not found.");

        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            if (await _uow.UserSettings.IsAutomationPausedAsync(userId, cancellationToken))
            {
                await _uow.RollbackTransactionAsync(cancellationToken);
                return FacadeResult<FormRun>.Failure(FacadeErrorCode.AutomationPaused, "Automation is currently paused by the global kill switch.");
            }

            var count = await _uow.Operations.TryIncrementDailyFormCountAsync(userId, userLocalDay, dailyFormCap, cancellationToken);
            if (count is null)
            {
                await _uow.RollbackTransactionAsync(cancellationToken);
                return FacadeResult<FormRun>.Failure(FacadeErrorCode.DailyCapReached, $"Daily form submission cap ({dailyFormCap}) reached.");
            }

            var template = uri is not null
                ? await _uow.FormEngine.GetActiveTemplateForDomainAsync(uri.Host, cancellationToken)
                : null;

            var run = new FormRun
            {
                UserId = userId,
                ApplicationId = applicationId,
                Url = url.Trim(),
                Status = FormRunStatus.Queued,
                TemplateId = template?.Id
            };

            await _uow.FormEngine.AddFormRunAsync(run, cancellationToken);
            await _uow.CommitTransactionAsync(cancellationToken);
            return FacadeResult<FormRun>.Success(run);
        }
        catch
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<FacadeResult<FormRun>> GetFormRunAsync(Guid userId, Guid formRunId, CancellationToken cancellationToken = default)
    {
        var run = await _uow.FormEngine.GetFormRunWithStepsAsync(userId, formRunId, cancellationToken);
        return run is null
            ? FacadeResult<FormRun>.Failure(FacadeErrorCode.NotFound, "Form run not found.")
            : FacadeResult<FormRun>.Success(run);
    }

    public async Task<FacadeResult> RecordStepProgressAsync(FormRunStep step, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(step.FormRunId, nameof(step.FormRunId))
            .ValidHttpUrl(step.PageUrl, nameof(step.PageUrl), required: true)
            .Required(step.Status, nameof(step.Status), 50);

        if (step.StepNo <= 0)
            v.AddError(nameof(step.StepNo), "StepNo must be >= 1.");

        if (v.HasErrors)
            return v.ToResult();

        await _uow.FormEngine.UpsertFormRunStepAsync(step, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> PauseForUserActionAsync(
        Guid userId,
        Guid formRunId,
        NeedsActionReason reason,
        string? detail = null,
        CancellationToken cancellationToken = default)
    {
        var run = await _uow.FormEngine.GetFormRunWithStepsAsync(userId, formRunId, cancellationToken);
        if (run is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Form run not found.");

        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            await _uow.FormEngine.UpdateFormRunStatusAsync(
                formRunId,
                FormRunStatus.NeedsUserAction,
                needsActionReason: reason,
                errorDetail: detail,
                cancellationToken: cancellationToken);

            await _uow.Applications.TransitionStatusAsync(
                userId,
                run.ApplicationId,
                ApplicationStatus.NeedsUserAction,
                EventActor.System,
                "form.needs_user_action",
                new ApplicationEventPayload { FormRunId = formRunId, Reason = reason.ToString() },
                cancellationToken: cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
            return FacadeResult.Success();
        }
        catch
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<FacadeResult> CompleteSubmissionAsync(
        Guid userId,
        Guid formRunId,
        string? confirmationStorageKey,
        string? confirmationText,
        CancellationToken cancellationToken = default)
    {
        var run = await _uow.FormEngine.GetFormRunWithStepsAsync(userId, formRunId, cancellationToken);
        if (run is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Form run not found.");

        var now = DateTimeOffset.UtcNow;

        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            await _uow.FormEngine.UpdateFormRunStatusAsync(
                formRunId,
                FormRunStatus.Submitted,
                confirmationStorageKey: confirmationStorageKey,
                confirmationText: confirmationText,
                finishedAt: now,
                cancellationToken: cancellationToken);

            if (run.TemplateId.HasValue)
                await _uow.FormEngine.RecordTemplateOutcomeAsync(run.TemplateId.Value, succeeded: true, cancellationToken);

            await _uow.Applications.TransitionStatusAsync(
                userId,
                run.ApplicationId,
                ApplicationStatus.Applied,
                EventActor.System,
                "form.submitted",
                new ApplicationEventPayload { FormRunId = formRunId },
                appliedAt: now,
                cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
            return FacadeResult.Success();
        }
        catch
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<FacadeResult> FailFormRunAsync(
        Guid userId,
        Guid formRunId,
        string errorCode,
        string? errorDetail,
        CancellationToken cancellationToken = default)
    {
        var run = await _uow.FormEngine.GetFormRunWithStepsAsync(userId, formRunId, cancellationToken);
        if (run is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Form run not found.");

        await _uow.FormEngine.UpdateFormRunStatusAsync(
            formRunId,
            FormRunStatus.Failed,
            errorCode: errorCode,
            errorDetail: errorDetail,
            finishedAt: DateTimeOffset.UtcNow,
            cancellationToken: cancellationToken);

        if (run.TemplateId.HasValue)
            await _uow.FormEngine.RecordTemplateOutcomeAsync(run.TemplateId.Value, succeeded: false, cancellationToken);

        return FacadeResult.Success();
    }

    public async Task<FacadeResult<FormTemplate>> SaveTemplateAsync(FormTemplate template, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .Required(template.Domain, nameof(template.Domain), 255);

        if (template.Version <= 0)
            v.AddError(nameof(template.Version), "Template Version must be >= 1.");

        if (v.HasErrors)
            return v.ToResult(template);

        template.Domain = template.Domain.Trim().ToLowerInvariant();
        template.UpdatedAt = DateTimeOffset.UtcNow;

        await _uow.FormEngine.AddTemplateAsync(template, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<FormTemplate>.Success(template);
    }

    public async Task<FacadeResult<IReadOnlyList<string>>> PurgeOldRunArtifactsAsync(int retentionDays = 30, CancellationToken cancellationToken = default)
    {
        var cutoff = DateTimeOffset.UtcNow.AddDays(-Math.Max(1, retentionDays));
        var keys = await _uow.FormEngine.PurgeCompletedRunArtifactsAsync(cutoff, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<IReadOnlyList<string>>.Success(keys);
    }
}
