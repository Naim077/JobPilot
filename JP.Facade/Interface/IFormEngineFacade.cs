using JP.Entities.Enums;
using JP.Entities.Forms;
using JP.Facade.Common;

namespace JP.Facade.Interface;

public interface IFormEngineFacade
{
    Task<FacadeResult<FormRun>> QueueFormRunAsync(Guid userId, Guid applicationId, string url, DateOnly userLocalDay, int dailyFormCap = 20, CancellationToken cancellationToken = default);
    Task<FacadeResult<FormRun>> GetFormRunAsync(Guid userId, Guid formRunId, CancellationToken cancellationToken = default);
    Task<FacadeResult> RecordStepProgressAsync(FormRunStep step, CancellationToken cancellationToken = default);
    Task<FacadeResult> PauseForUserActionAsync(Guid userId, Guid formRunId, NeedsActionReason reason, string? detail = null, CancellationToken cancellationToken = default);
    Task<FacadeResult> CompleteSubmissionAsync(Guid userId, Guid formRunId, string? confirmationStorageKey, string? confirmationText, CancellationToken cancellationToken = default);
    Task<FacadeResult> FailFormRunAsync(Guid userId, Guid formRunId, string errorCode, string? errorDetail, CancellationToken cancellationToken = default);

    Task<FacadeResult<FormTemplate>> SaveTemplateAsync(FormTemplate template, CancellationToken cancellationToken = default);
    Task<FacadeResult<IReadOnlyList<string>>> PurgeOldRunArtifactsAsync(int retentionDays = 30, CancellationToken cancellationToken = default);
}
