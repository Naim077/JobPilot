using JP.Entities.Enums;
using JP.Entities.Forms;

namespace JP.DataAccess.Interface;

/// <summary>
/// Module G (Form Engine): Manages Playwright form-fill runs, multi-step progress/screenshots, and platform-wide form templates.
/// </summary>
public interface IFormEngineRepository
{
    // Form Runs
    Task<FormRun?> GetFormRunWithStepsAsync(Guid userId, Guid formRunId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FormRun>> GetFormRunsByApplicationAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FormRun>> GetRunsByStatusAsync(Guid userId, FormRunStatus status, CancellationToken cancellationToken = default);
    Task AddFormRunAsync(FormRun formRun, CancellationToken cancellationToken = default);

    Task UpdateFormRunStatusAsync(
        Guid formRunId,
        FormRunStatus status,
        NeedsActionReason? needsActionReason = null,
        string? workerId = null,
        string? confirmationStorageKey = null,
        string? confirmationText = null,
        string? errorCode = null,
        string? errorDetail = null,
        DateTimeOffset? finishedAt = null,
        CancellationToken cancellationToken = default);

    // Multi-Page Form Steps (FR-5.6)
    Task UpsertFormRunStepAsync(FormRunStep step, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FormRunStep>> GetStepsAsync(Guid formRunId, CancellationToken cancellationToken = default);

    // Platform-Wide Form Templates (Greenhouse, Lever, Workable, Custom)
    Task<FormTemplate?> GetActiveTemplateForDomainAsync(string domain, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FormTemplate>> GetTemplatesByPlatformAsync(FormPlatform platform, bool enabledOnly = true, CancellationToken cancellationToken = default);
    Task AddTemplateAsync(FormTemplate template, CancellationToken cancellationToken = default);
    void UpdateTemplate(FormTemplate template);
    Task RecordTemplateOutcomeAsync(Guid templateId, bool succeeded, CancellationToken cancellationToken = default);

    // Retention Policy (Section 7: delete screenshots & field values 30 days after successful submission)
    Task<IReadOnlyList<string>> PurgeCompletedRunArtifactsAsync(DateTimeOffset submittedBeforeUtc, CancellationToken cancellationToken = default);
}
