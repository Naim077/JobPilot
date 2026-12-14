using System.Security.Cryptography;
using System.Text;
using JP.DataAccess.Interface;
using JP.DataAccess.Interface.Models;
using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using JP.Facade.Common;
using JP.Facade.Interface;

namespace JP.Facade.Implementation;

public sealed class ApplicationFacade : IApplicationFacade
{
    private readonly IUnitOfWork _uow;

    public ApplicationFacade(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<FacadeResult<PagedResult<Application>>> GetTrackerAsync(
        Guid userId,
        ApplicationTrackerFilter filter,
        CancellationToken cancellationToken = default)
        => FacadeResult<PagedResult<Application>>.Success(await _uow.Applications.GetTrackerAsync(userId, filter, cancellationToken));

    public async Task<FacadeResult<Application>> GetDetailsAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken = default)
    {
        var app = await _uow.Applications.GetDetailsAsync(userId, applicationId, cancellationToken);
        return app is null
            ? FacadeResult<Application>.Failure(FacadeErrorCode.NotFound, "Application not found.")
            : FacadeResult<Application>.Success(app);
    }

    public async Task<FacadeResult<Application>> CreateApplicationAsync(Application application, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(application.UserId, nameof(application.UserId))
            .NotEmpty(application.CompanyId, nameof(application.CompanyId))
            .Required(application.RoleTitle, nameof(application.RoleTitle), 300);

        if (v.HasErrors)
            return v.ToResult(application);

        var company = await _uow.JobDiscovery.GetCompanyByIdAsync(application.CompanyId, cancellationToken);
        if (company is null)
            return FacadeResult<Application>.Failure(FacadeErrorCode.NotFound, "Company does not exist.");

        if (await _uow.JobDiscovery.IsCompanyBlockedAsync(application.UserId, application.CompanyId, cancellationToken))
            return FacadeResult<Application>.Failure(FacadeErrorCode.CompanyBlocked, $"Company '{company.Name}' is on your blocklist.");

        if (application.PostingId.HasValue)
        {
            var posting = await _uow.JobDiscovery.GetPostingByIdAsync(application.UserId, application.PostingId.Value, cancellationToken);
            if (posting is null)
                return FacadeResult<Application>.Failure(FacadeErrorCode.NotFound, "Referenced job posting does not exist.");

            if (await _uow.Applications.ExistsByPostingAsync(application.UserId, application.PostingId.Value, cancellationToken))
                return FacadeResult<Application>.Failure(FacadeErrorCode.Duplicate, "You have already created an application for this posting.");
        }

        if (application.CvDocumentId.HasValue)
        {
            var cv = await _uow.ProfileVault.GetDocumentByIdAsync(application.UserId, application.CvDocumentId.Value, cancellationToken);
            if (cv is null)
                return FacadeResult<Application>.Failure(FacadeErrorCode.NotFound, "Selected CV document was not found in your vault.");
        }

        if (string.IsNullOrWhiteSpace(application.IdempotencyKey))
            application.IdempotencyKey = ComputeIdempotencyKey(application.UserId, application.CompanyId, application.RoleTitle, application.Method);

        if (await _uow.Applications.ExistsByIdempotencyKeyAsync(application.IdempotencyKey, cancellationToken))
            return FacadeResult<Application>.Failure(FacadeErrorCode.Duplicate, "An identical application for this company, role, and method already exists.");

        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            await _uow.Applications.AddAsync(application, cancellationToken);
            await _uow.Applications.AppendEventAsync(
                new ApplicationEvent
                {
                    UserId = application.UserId,
                    ApplicationId = application.Id,
                    Type = "application.created",
                    Actor = EventActor.User,
                    FromStatus = null,
                    ToStatus = application.Status,
                    OccurredAt = DateTimeOffset.UtcNow
                },
                cancellationToken);

            if (application.PostingId.HasValue && application.Status == ApplicationStatus.Applied)
                await _uow.JobDiscovery.UpdatePostingStateAsync(application.UserId, application.PostingId.Value, JobPostingState.Applied, cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
            return FacadeResult<Application>.Success(application);
        }
        catch
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<FacadeResult> TransitionStatusAsync(
        Guid userId,
        Guid applicationId,
        ApplicationStatus newStatus,
        EventActor actor,
        string? note = null,
        DateTimeOffset? appliedAt = null,
        CancellationToken cancellationToken = default)
    {
        var app = await _uow.Applications.GetDetailsAsync(userId, applicationId, cancellationToken);
        if (app is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Application not found.");

        if (app.Status == newStatus)
            return FacadeResult.Success();

        if (!IsValidStatusTransition(app.Status, newStatus))
            return FacadeResult.Failure(
                FacadeErrorCode.InvalidStateTransition,
                $"Cannot transition application status from '{app.Status}' to '{newStatus}'.");

        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            await _uow.Applications.TransitionStatusAsync(
                userId,
                applicationId,
                newStatus,
                actor,
                $"status.{newStatus.ToString().ToLowerInvariant()}",
                string.IsNullOrWhiteSpace(note) ? null : new ApplicationEventPayload { Note = note.Trim() },
                appliedAt,
                cancellationToken);

            if (newStatus is ApplicationStatus.Acknowledged or ApplicationStatus.UnderReview
                or ApplicationStatus.InterviewScheduled or ApplicationStatus.Interviewed
                or ApplicationStatus.Offer or ApplicationStatus.Rejected or ApplicationStatus.Withdrawn)
            {
                await _uow.InterviewsAndReminders.CancelPendingRemindersForApplicationAsync(
                    userId,
                    applicationId,
                    ReminderKind.Followup,
                    cancellationToken);
            }

            await _uow.CommitTransactionAsync(cancellationToken);
            return FacadeResult.Success();
        }
        catch
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<FacadeResult> DeleteApplicationAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken = default)
    {
        var app = await _uow.Applications.GetDetailsAsync(userId, applicationId, cancellationToken);
        if (app is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Application not found.");

        await _uow.Applications.SoftDeleteAsync(userId, applicationId, DateTimeOffset.UtcNow, cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<IReadOnlyList<ApplicationDraft>>> GetApprovalQueueAsync(Guid userId, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<ApplicationDraft>>.Success(await _uow.Applications.GetApprovalQueueAsync(userId, cancellationToken));

    public async Task<FacadeResult<ApplicationDraft>> CreateDraftAsync(ApplicationDraft draft, CancellationToken cancellationToken = default)
    {
        var v = await ValidateDraftAsync(draft, cancellationToken);
        if (v.HasErrors)
            return v.ToResult(draft);

        var app = await _uow.Applications.GetDetailsAsync(draft.UserId, draft.ApplicationId, cancellationToken);
        if (app is null)
            return FacadeResult<ApplicationDraft>.Failure(FacadeErrorCode.NotFound, "Target application was not found.");

        if (draft.Flags?.UnverifiedClaims is { Count: > 0 } && draft.Status == DraftStatus.Approved)
            draft.Status = DraftStatus.NeedsApproval;

        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            await _uow.Applications.AddDraftAsync(draft, cancellationToken);

            if (draft.Status == DraftStatus.NeedsApproval && app.Status == ApplicationStatus.Draft)
            {
                await _uow.Applications.TransitionStatusAsync(
                    draft.UserId,
                    draft.ApplicationId,
                    ApplicationStatus.NeedsApproval,
                    EventActor.System,
                    "draft.awaiting_approval",
                    new ApplicationEventPayload { DraftId = draft.Id },
                    cancellationToken: cancellationToken);
            }

            await _uow.CommitTransactionAsync(cancellationToken);
            return FacadeResult<ApplicationDraft>.Success(draft);
        }
        catch
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<FacadeResult<ApplicationDraft>> UpdateDraftContentAsync(
        Guid userId,
        Guid draftId,
        List<string> toAddresses,
        string? subject,
        string body,
        List<Guid> attachmentDocumentIds,
        CancellationToken cancellationToken = default)
    {
        var draft = await _uow.Applications.GetDraftByIdAsync(userId, draftId, cancellationToken);
        if (draft is null)
            return FacadeResult<ApplicationDraft>.Failure(FacadeErrorCode.NotFound, "Draft not found.");

        if (draft.Status is DraftStatus.Sending or DraftStatus.Sent)
            return FacadeResult<ApplicationDraft>.Failure(FacadeErrorCode.Conflict, "Cannot edit a draft that is already sending or sent.");

        draft.ToAddresses = toAddresses;
        draft.Subject = subject;
        draft.Body = body;
        draft.AttachmentDocumentIds = attachmentDocumentIds;

        var v = await ValidateDraftAsync(draft, cancellationToken);
        if (v.HasErrors)
            return v.ToResult(draft);

        _uow.Applications.UpdateDraft(draft);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<ApplicationDraft>.Success(draft);
    }

    public async Task<FacadeResult> ApproveDraftAsync(
        Guid userId,
        Guid draftId,
        bool acknowledgeUnverifiedClaims = false,
        CancellationToken cancellationToken = default)
    {
        var draft = await _uow.Applications.GetDraftByIdAsync(userId, draftId, cancellationToken);
        if (draft is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Draft not found.");

        if (draft.Status is not (DraftStatus.Draft or DraftStatus.NeedsApproval or DraftStatus.Failed))
            return FacadeResult.Failure(FacadeErrorCode.InvalidStateTransition, $"Cannot approve a draft in '{draft.Status}' state.");

        if (draft.Flags?.UnverifiedClaims is { Count: > 0 } && !acknowledgeUnverifiedClaims)
            return FacadeResult.Failure(
                FacadeErrorCode.UnverifiedClaims,
                "Draft contains unverified claims not found in your profile. Explicit acknowledgment is required before approval.");

        draft.Status = DraftStatus.Approved;
        draft.ApprovedAt = DateTimeOffset.UtcNow;
        draft.Error = null;

        _uow.Applications.UpdateDraft(draft);
        await _uow.Operations.WriteAuditLogAsync(
            userId,
            AuditActor.User,
            "draft.approved",
            "application_drafts",
            draftId.ToString(),
            cancellationToken: cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> RejectDraftAsync(Guid userId, Guid draftId, string? reason = null, CancellationToken cancellationToken = default)
    {
        var draft = await _uow.Applications.GetDraftByIdAsync(userId, draftId, cancellationToken);
        if (draft is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Draft not found.");

        if (draft.Status is DraftStatus.Sending or DraftStatus.Sent)
            return FacadeResult.Failure(FacadeErrorCode.Conflict, "Cannot reject a draft that is already sending or sent.");

        draft.Status = DraftStatus.Rejected;
        draft.Error = reason?.Trim();

        _uow.Applications.UpdateDraft(draft);
        await _uow.Operations.WriteAuditLogAsync(
            userId,
            AuditActor.User,
            "draft.rejected",
            "application_drafts",
            draftId.ToString(),
            string.IsNullOrWhiteSpace(reason) ? null : new AuditPayload { Summary = reason.Trim() },
            cancellationToken: cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<ApplicationDraft>> BeginAuthorizedEmailSendAsync(
        Guid userId,
        Guid draftId,
        DateOnly userLocalDay,
        CancellationToken cancellationToken = default)
    {
        var draft = await _uow.Applications.GetDraftByIdAsync(userId, draftId, cancellationToken);
        if (draft is null)
            return FacadeResult<ApplicationDraft>.Failure(FacadeErrorCode.NotFound, "Draft not found.");

        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            if (await _uow.UserSettings.IsAutomationPausedAsync(userId, cancellationToken))
            {
                await _uow.RollbackTransactionAsync(cancellationToken);
                return FacadeResult<ApplicationDraft>.Failure(FacadeErrorCode.AutomationPaused, "Automation is currently paused by the global kill switch.");
            }

            var claimed = await _uow.Applications.TryClaimDraftForSendingAsync(draftId, cancellationToken);
            if (!claimed)
            {
                await _uow.RollbackTransactionAsync(cancellationToken);
                return FacadeResult<ApplicationDraft>.Failure(FacadeErrorCode.Conflict, "Draft is not approved or was already claimed by another worker.");
            }

            var settings = await _uow.UserSettings.GetSettingsAsync(userId, cancellationToken);
            var dailyCap = settings?.DailyEmailCap ?? 20;

            var newDailyCount = await _uow.Operations.TryIncrementDailyEmailCountAsync(userId, userLocalDay, dailyCap, cancellationToken);
            if (newDailyCount is null)
            {
                await _uow.RollbackTransactionAsync(cancellationToken);
                return FacadeResult<ApplicationDraft>.Failure(FacadeErrorCode.DailyCapReached, $"Daily email send cap ({dailyCap}) has been reached.");
            }

            await _uow.CommitTransactionAsync(cancellationToken);
            draft.Status = DraftStatus.Sending;
            return FacadeResult<ApplicationDraft>.Success(draft);
        }
        catch
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<FacadeResult> CompleteEmailSendAsync(
        Guid userId,
        Guid draftId,
        string providerMessageId,
        int followUpDays = 7,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(providerMessageId))
            return FacadeResult.Failure(FacadeErrorCode.ValidationFailed, "ProviderMessageId is required.");

        var draft = await _uow.Applications.GetDraftByIdAsync(userId, draftId, cancellationToken);
        if (draft is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Draft not found.");

        var now = DateTimeOffset.UtcNow;

        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            await _uow.Applications.MarkDraftSentAsync(draftId, providerMessageId.Trim(), now, cancellationToken);

            await _uow.Applications.TransitionStatusAsync(
                userId,
                draft.ApplicationId,
                ApplicationStatus.Applied,
                EventActor.System,
                "email.sent",
                new ApplicationEventPayload { DraftId = draftId },
                appliedAt: now,
                cancellationToken);

            if (draft.Application.PostingId.HasValue)
            {
                await _uow.JobDiscovery.UpdatePostingStateAsync(
                    userId,
                    draft.Application.PostingId.Value,
                    JobPostingState.Applied,
                    cancellationToken);
            }

            if (followUpDays > 0)
            {
                await _uow.InterviewsAndReminders.AddReminderAsync(
                    new Reminder
                    {
                        UserId = userId,
                        ApplicationId = draft.ApplicationId,
                        Kind = ReminderKind.Followup,
                        DueAt = now.AddDays(followUpDays),
                        State = ReminderState.Pending,
                        Payload = new ReminderPayload
                        {
                            Title = $"Follow up on {draft.Application.RoleTitle}",
                            Message = $"No reply received after {followUpDays} days."
                        }
                    },
                    cancellationToken);
            }

            await _uow.Operations.WriteAuditLogAsync(
                userId,
                AuditActor.System,
                "email.sent",
                "application_drafts",
                draftId.ToString(),
                new AuditPayload { Summary = $"Sent email for application '{draft.Application.RoleTitle}'" },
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

    public async Task<FacadeResult> FailEmailSendAsync(Guid draftId, string error, CancellationToken cancellationToken = default)
    {
        await _uow.Applications.MarkDraftFailedAsync(draftId, string.IsNullOrWhiteSpace(error) ? "Unknown send error." : error, cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<Contact>> SaveContactAsync(Contact contact, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(contact.UserId, nameof(contact.UserId))
            .NotEmpty(contact.CompanyId, nameof(contact.CompanyId))
            .Required(contact.Name, nameof(contact.Name), 200)
            .ValidEmail(contact.Email, nameof(contact.Email))
            .MaxLength(contact.Phone, nameof(contact.Phone), 50)
            .MaxLength(contact.JobTitle, nameof(contact.JobTitle), 200);

        if (v.HasErrors)
            return v.ToResult(contact);

        var saved = await _uow.Applications.UpsertContactAsync(contact, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<Contact>.Success(saved);
    }

    public async Task<FacadeResult<IReadOnlyList<Contact>>> GetCompanyContactsAsync(Guid userId, Guid companyId, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<Contact>>.Success(await _uow.Applications.GetContactsByCompanyAsync(userId, companyId, cancellationToken));

    private async Task<ValidationCollector> ValidateDraftAsync(ApplicationDraft draft, CancellationToken cancellationToken)
    {
        var v = new ValidationCollector()
            .NotEmpty(draft.UserId, nameof(draft.UserId))
            .NotEmpty(draft.ApplicationId, nameof(draft.ApplicationId))
            .Required(draft.Body, nameof(draft.Body))
            .MaxLength(draft.Subject, nameof(draft.Subject), 500);

        if (draft.Kind is DraftKind.Email or DraftKind.FollowupEmail)
        {
            if (draft.ToAddresses.Count == 0)
                v.AddError(nameof(draft.ToAddresses), "At least one recipient email address is required.");
            else
            {
                foreach (var addr in draft.ToAddresses)
                    v.ValidEmail(addr, nameof(draft.ToAddresses));
            }
        }

        foreach (var docId in draft.AttachmentDocumentIds.Distinct())
        {
            var doc = await _uow.ProfileVault.GetDocumentByIdAsync(draft.UserId, docId, cancellationToken);
            if (doc is null)
                v.AddError(nameof(draft.AttachmentDocumentIds), $"Attached document '{docId}' was not found in your vault.");
        }

        return v;
    }

    private static bool IsValidStatusTransition(ApplicationStatus from, ApplicationStatus to)
    {
        if (to is ApplicationStatus.Withdrawn or ApplicationStatus.Rejected)
            return true;

        return (from, to) switch
        {
            (ApplicationStatus.Draft, ApplicationStatus.NeedsApproval or ApplicationStatus.NeedsUserAction or ApplicationStatus.Applied) => true,
            (ApplicationStatus.NeedsApproval, ApplicationStatus.Draft or ApplicationStatus.NeedsUserAction or ApplicationStatus.Applied) => true,
            (ApplicationStatus.NeedsUserAction, ApplicationStatus.NeedsApproval or ApplicationStatus.Applied) => true,
            (ApplicationStatus.Applied, ApplicationStatus.Acknowledged or ApplicationStatus.UnderReview or ApplicationStatus.InterviewScheduled or ApplicationStatus.Offer or ApplicationStatus.NoResponse) => true,
            (ApplicationStatus.Acknowledged, ApplicationStatus.UnderReview or ApplicationStatus.InterviewScheduled or ApplicationStatus.Offer or ApplicationStatus.NoResponse) => true,
            (ApplicationStatus.UnderReview, ApplicationStatus.InterviewScheduled or ApplicationStatus.Interviewed or ApplicationStatus.Offer or ApplicationStatus.NoResponse) => true,
            (ApplicationStatus.InterviewScheduled, ApplicationStatus.Interviewed or ApplicationStatus.Offer) => true,
            (ApplicationStatus.Interviewed, ApplicationStatus.InterviewScheduled or ApplicationStatus.Offer) => true,
            _ => false
        };
    }

    private static string ComputeIdempotencyKey(Guid userId, Guid companyId, string roleTitle, ApplicationSubmissionMethod method)
    {
        var normalizedRole = string.Join(' ', roleTitle.Trim().ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
        var raw = $"{userId:N}|{companyId:N}|{normalizedRole}|{method}";
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
    }
}
