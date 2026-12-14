using JP.DataAccess.Interface.Models;
using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;

namespace JP.DataAccess.Interface;

/// <summary>
/// Module E (Applications & Tracking): Manages applications, approval drafts, exactly-once send claims, append-only timeline events, and HR contacts.
/// </summary>
public interface IApplicationRepository : IRepository<Application>
{
    // Deduplication & Idempotency (FR-3.5, NFR-11)
    Task<bool> ExistsByPostingAsync(Guid userId, Guid postingId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    // Tracker & Details
    Task<PagedResult<Application>> GetTrackerAsync(Guid userId, ApplicationTrackerFilter filter, CancellationToken cancellationToken = default);
    Task<Application?> GetDetailsAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Application>> FindCandidateApplicationsForMatchingAsync(
        Guid userId,
        string? companyDomain,
        string? companyName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates Application.Status + LastActivityAt and appends an ApplicationEvent in the same transaction.
    /// </summary>
    Task TransitionStatusAsync(
        Guid userId,
        Guid applicationId,
        ApplicationStatus newStatus,
        EventActor actor,
        string eventType,
        ApplicationEventPayload? payload = null,
        DateTimeOffset? appliedAt = null,
        CancellationToken cancellationToken = default);

    Task SoftDeleteAsync(Guid userId, Guid applicationId, DateTimeOffset deletedAt, CancellationToken cancellationToken = default);

    // Application Drafts & Approval Queue
    Task<ApplicationDraft?> GetDraftByIdAsync(Guid userId, Guid draftId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApplicationDraft>> GetDraftsByApplicationAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApplicationDraft>> GetApprovalQueueAsync(Guid userId, CancellationToken cancellationToken = default);
    Task AddDraftAsync(ApplicationDraft draft, CancellationToken cancellationToken = default);
    void UpdateDraft(ApplicationDraft draft);

    /// <summary>
    /// Atomic exactly-once send claim: UPDATE application_drafts SET status = 'sending' WHERE id = @id AND status = 'approved' RETURNING id.
    /// Returns true if this worker successfully claimed ownership; false if another worker already claimed it.
    /// </summary>
    Task<bool> TryClaimDraftForSendingAsync(Guid draftId, CancellationToken cancellationToken = default);

    Task MarkDraftSentAsync(Guid draftId, string providerMessageId, DateTimeOffset sentAt, CancellationToken cancellationToken = default);
    Task MarkDraftFailedAsync(Guid draftId, string error, CancellationToken cancellationToken = default);

    // Append-Only Application Events (Timeline)
    Task AppendEventAsync(ApplicationEvent applicationEvent, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApplicationEvent>> GetTimelineAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken = default);

    // HR Contacts
    Task<IReadOnlyList<Contact>> GetContactsByCompanyAsync(Guid userId, Guid companyId, CancellationToken cancellationToken = default);
    Task<Contact?> FindContactByEmailAsync(Guid userId, string email, CancellationToken cancellationToken = default);
    Task<Contact?> FindContactByPhoneAsync(Guid userId, string normalizedPhone, CancellationToken cancellationToken = default);
    Task<Contact> UpsertContactAsync(Contact contact, CancellationToken cancellationToken = default);
}
