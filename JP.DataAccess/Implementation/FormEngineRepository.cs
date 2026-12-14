using JP.DataAccess.Interface;
using JP.Entities.Enums;
using JP.Entities.Forms;
using Microsoft.EntityFrameworkCore;

namespace JP.DataAccess.Implementation;

/// <summary>
/// EF Core 10 implementation for Module G (Headless Browser Form Engine &amp; Platform Templates).
/// </summary>
public sealed class FormEngineRepository : IFormEngineRepository
{
    private readonly ApplicationDbContext _context;

    public FormEngineRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<FormRun?> GetFormRunWithStepsAsync(Guid userId, Guid formRunId, CancellationToken cancellationToken = default)
        => await _context.FormRuns
            .AsNoTracking()
            .Include(r => r.Template)
            .Include(r => r.Steps.OrderBy(s => s.StepNo))
            .FirstOrDefaultAsync(r => r.UserId == userId && r.Id == formRunId, cancellationToken);

    public async Task<IReadOnlyList<FormRun>> GetFormRunsByApplicationAsync(
        Guid userId,
        Guid applicationId,
        CancellationToken cancellationToken = default)
        => await _context.FormRuns
            .AsNoTracking()
            .Include(r => r.Steps.OrderBy(s => s.StepNo))
            .Where(r => r.UserId == userId && r.ApplicationId == applicationId)
            .OrderByDescending(r => r.StartedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<FormRun>> GetRunsByStatusAsync(
        Guid userId,
        FormRunStatus status,
        CancellationToken cancellationToken = default)
        => await _context.FormRuns
            .AsNoTracking()
            .Include(r => r.Application)
            .ThenInclude(a => a.Company)
            .Where(r => r.UserId == userId && r.Status == status)
            .OrderByDescending(r => r.StartedAt)
            .ToListAsync(cancellationToken);

    public async Task AddFormRunAsync(FormRun formRun, CancellationToken cancellationToken = default)
        => await _context.FormRuns.AddAsync(formRun, cancellationToken);

    public async Task UpdateFormRunStatusAsync(
        Guid formRunId,
        FormRunStatus status,
        NeedsActionReason? needsActionReason = null,
        string? workerId = null,
        string? confirmationStorageKey = null,
        string? confirmationText = null,
        string? errorCode = null,
        string? errorDetail = null,
        DateTimeOffset? finishedAt = null,
        CancellationToken cancellationToken = default)
    {
        await _context.FormRuns
            .IgnoreQueryFilters()
            .Where(r => r.Id == formRunId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(r => r.Status, status)
                    .SetProperty(r => r.NeedsActionReason, needsActionReason)
                    .SetProperty(r => r.WorkerId, r => workerId ?? r.WorkerId)
                    .SetProperty(r => r.ConfirmationStorageKey, r => confirmationStorageKey ?? r.ConfirmationStorageKey)
                    .SetProperty(r => r.ConfirmationText, r => confirmationText ?? r.ConfirmationText)
                    .SetProperty(r => r.ErrorCode, errorCode)
                    .SetProperty(r => r.ErrorDetail, errorDetail)
                    .SetProperty(r => r.FinishedAt, r => finishedAt ?? r.FinishedAt),
                cancellationToken);
    }

    public async Task UpsertFormRunStepAsync(FormRunStep step, CancellationToken cancellationToken = default)
    {
        var existing = await _context.FormRunSteps
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.FormRunId == step.FormRunId && s.StepNo == step.StepNo, cancellationToken);

        if (existing is null)
        {
            await _context.FormRunSteps.AddAsync(step, cancellationToken);
            return;
        }

        existing.PageUrl = step.PageUrl;
        existing.Fields = step.Fields;
        existing.ScreenshotStorageKey = step.ScreenshotStorageKey;
        existing.Status = step.Status;
        existing.Error = step.Error;
    }

    public async Task<IReadOnlyList<FormRunStep>> GetStepsAsync(Guid formRunId, CancellationToken cancellationToken = default)
        => await _context.FormRunSteps
            .AsNoTracking()
            .Where(s => s.FormRunId == formRunId)
            .OrderBy(s => s.StepNo)
            .ToListAsync(cancellationToken);

    public async Task<FormTemplate?> GetActiveTemplateForDomainAsync(string domain, CancellationToken cancellationToken = default)
    {
        var normalized = domain.Trim().ToLowerInvariant();
        return await _context.FormTemplates
            .AsNoTracking()
            .Where(t => t.IsEnabled && t.Domain.ToLower() == normalized)
            .OrderByDescending(t => t.Version)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FormTemplate>> GetTemplatesByPlatformAsync(
        FormPlatform platform,
        bool enabledOnly = true,
        CancellationToken cancellationToken = default)
    {
        var query = _context.FormTemplates
            .AsNoTracking()
            .Where(t => t.Platform == platform);

        if (enabledOnly)
        {
            query = query.Where(t => t.IsEnabled);
        }

        return await query
            .OrderBy(t => t.Domain)
            .ThenByDescending(t => t.Version)
            .ToListAsync(cancellationToken);
    }

    public async Task AddTemplateAsync(FormTemplate template, CancellationToken cancellationToken = default)
        => await _context.FormTemplates.AddAsync(template, cancellationToken);

    public void UpdateTemplate(FormTemplate template)
        => _context.FormTemplates.Update(template);

    public async Task RecordTemplateOutcomeAsync(Guid templateId, bool succeeded, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        if (succeeded)
        {
            await _context.FormTemplates
                .Where(t => t.Id == templateId)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(t => t.SuccessCount, t => t.SuccessCount + 1)
                        .SetProperty(t => t.UpdatedAt, now),
                    cancellationToken);
        }
        else
        {
            await _context.FormTemplates
                .Where(t => t.Id == templateId)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(t => t.FailureCount, t => t.FailureCount + 1)
                        .SetProperty(t => t.UpdatedAt, now),
                    cancellationToken);
        }
    }

    public async Task<IReadOnlyList<string>> PurgeCompletedRunArtifactsAsync(
        DateTimeOffset submittedBeforeUtc,
        CancellationToken cancellationToken = default)
    {
        var stepsToPurge = await _context.FormRunSteps
            .IgnoreQueryFilters()
            .Where(s => s.FormRun.Status == FormRunStatus.Submitted
                        && s.FormRun.FinishedAt != null
                        && s.FormRun.FinishedAt < submittedBeforeUtc
                        && (s.ScreenshotStorageKey != null || s.Fields.Count > 0))
            .ToListAsync(cancellationToken);

        var storageKeys = new List<string>();
        foreach (var step in stepsToPurge)
        {
            if (!string.IsNullOrWhiteSpace(step.ScreenshotStorageKey))
            {
                storageKeys.Add(step.ScreenshotStorageKey);
                step.ScreenshotStorageKey = null;
            }

            step.Fields = [];
        }

        return storageKeys;
    }
}
