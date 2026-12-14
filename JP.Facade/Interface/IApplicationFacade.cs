using JP.DataAccess.Interface.Models;
using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.Facade.Common;

namespace JP.Facade.Interface;

public interface IApplicationFacade
{
    Task<FacadeResult<PagedResult<Application>>> GetTrackerAsync(Guid userId, ApplicationTrackerFilter filter, CancellationToken cancellationToken = default);
    Task<FacadeResult<Application>> GetDetailsAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken = default);
    Task<FacadeResult<Application>> CreateApplicationAsync(Application application, CancellationToken cancellationToken = default);
    Task<FacadeResult> TransitionStatusAsync(
        Guid userId,
        Guid applicationId,
        ApplicationStatus newStatus,
        EventActor actor,
        string? note = null,
        DateTimeOffset? appliedAt = null,
        CancellationToken cancellationToken = default);
    Task<FacadeResult> DeleteApplicationAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken = default);

    Task<FacadeResult<IReadOnlyList<ApplicationDraft>>> GetApprovalQueueAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<ApplicationDraft>> CreateDraftAsync(ApplicationDraft draft, CancellationToken cancellationToken = default);
    Task<FacadeResult<ApplicationDraft>> UpdateDraftContentAsync(
        Guid userId,
        Guid draftId,
        List<string> toAddresses,
        string? subject,
        string body,
        List<Guid> attachmentDocumentIds,
        CancellationToken cancellationToken = default);
    Task<FacadeResult> ApproveDraftAsync(Guid userId, Guid draftId, bool acknowledgeUnverifiedClaims = false, CancellationToken cancellationToken = default);
    Task<FacadeResult> RejectDraftAsync(Guid userId, Guid draftId, string? reason = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates global kill switch, atomically claims the approved draft, and consumes 1 slot from the user's daily email cap.
    /// </summary>
    Task<FacadeResult<ApplicationDraft>> BeginAuthorizedEmailSendAsync(Guid userId, Guid draftId, DateOnly userLocalDay, CancellationToken cancellationToken = default);
    Task<FacadeResult> CompleteEmailSendAsync(Guid userId, Guid draftId, string providerMessageId, int followUpDays = 7, CancellationToken cancellationToken = default);
    Task<FacadeResult> FailEmailSendAsync(Guid draftId, string error, CancellationToken cancellationToken = default);

    Task<FacadeResult<Contact>> SaveContactAsync(Contact contact, CancellationToken cancellationToken = default);
    Task<FacadeResult<IReadOnlyList<Contact>>> GetCompanyContactsAsync(Guid userId, Guid companyId, CancellationToken cancellationToken = default);
}
