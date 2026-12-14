using JP.Entities.Email;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using JP.Facade.Common;

namespace JP.Facade.Interface;

public interface IEmailIntegrationFacade
{
    Task<FacadeResult<IReadOnlyList<ConnectedAccount>>> GetConnectedAccountsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<ConnectedAccount>> ConnectAccountAsync(ConnectedAccount account, CancellationToken cancellationToken = default);
    Task<FacadeResult> RevokeAccountAsync(Guid userId, Guid accountId, CancellationToken cancellationToken = default);

    Task<FacadeResult<EmailMessage>> IngestMessageAsync(EmailThread thread, EmailMessage message, CancellationToken cancellationToken = default);
    Task<FacadeResult> ApplyClassificationAsync(
        Guid messageId,
        EmailClassification classification,
        decimal confidence,
        ExtractedEmailEntities? extracted,
        CancellationToken cancellationToken = default);
    Task<FacadeResult<IReadOnlyList<EmailMessage>>> GetMessagesNeedingReviewAsync(Guid userId, int limit = 50, CancellationToken cancellationToken = default);
    Task<FacadeResult> ConfirmMessageApplicationMatchAsync(Guid userId, Guid messageId, Guid applicationId, CancellationToken cancellationToken = default);

    Task<FacadeResult<IReadOnlyList<ImportJob>>> GetMailboxImportJobsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<ImportJob?>> ClaimNextMailboxImportJobAsync(CancellationToken cancellationToken = default);
    Task<FacadeResult> UpdateMailboxImportJobProgressAsync(
        Guid importJobId,
        ImportJobStatus status,
        int progress,
        int foundCount,
        string? error = null,
        DateTimeOffset? finishedAt = null,
        CancellationToken cancellationToken = default);
    Task<FacadeResult> UpdateMailboxOAuthTokensAsync(
        Guid accountId,
        byte[] accessTokenEnc,
        byte[]? refreshTokenEnc,
        DateTimeOffset? tokenExpiresAt,
        CancellationToken cancellationToken = default);
    Task<FacadeResult> MarkMailboxAccountNeedsReconnectAsync(
        Guid accountId,
        string reason,
        CancellationToken cancellationToken = default);
    Task<FacadeResult> UpdateMailboxSyncStateAsync(
        Guid accountId,
        DateTimeOffset syncedAt,
        CancellationToken cancellationToken = default);

    Task<FacadeResult<int>> QueueDueMailboxSyncJobsAsync(
        DateTimeOffset dueBeforeUtc,
        CancellationToken cancellationToken = default);
    Task<FacadeResult<ImportJob>> StartMailboxImportAsync(ImportJob importJob, CancellationToken cancellationToken = default);
    Task<FacadeResult<int>> PurgeExpiredSnippetsAsync(CancellationToken cancellationToken = default);
}
