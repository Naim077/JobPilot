using JP.Entities.Email;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;

namespace JP.DataAccess.Interface;

/// <summary>
/// Module F (Email Integration): Manages OAuth connected accounts, threads, idempotent message ingestion, classification, matching, and mailbox imports.
/// </summary>
public interface IEmailRepository
{
    // Connected Accounts (Gmail / Outlook OAuth)
    Task<ConnectedAccount?> GetConnectedAccountByIdAsync(Guid accountId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ConnectedAccount>> GetConnectedAccountsForUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ConnectedAccount>> GetActiveAccountsDueForSyncAsync(DateTimeOffset thresholdUtc, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ConnectedAccount>> GetAccountsWithExpiringWatchAsync(DateTimeOffset expiresBeforeUtc, CancellationToken cancellationToken = default);
    Task UpsertConnectedAccountAsync(ConnectedAccount account, CancellationToken cancellationToken = default);
    Task UpdateOAuthTokensAsync(
        Guid accountId,
        byte[] accessTokenEnc,
        byte[]? refreshTokenEnc,
        DateTimeOffset? tokenExpiresAt,
        CancellationToken cancellationToken = default);
    Task UpdateSyncStateAsync(
        Guid accountId,
        string? syncCursor,
        DateTimeOffset syncedAt,
        DateTimeOffset? watchExpiresAt = null,
        string? lastError = null,
        CancellationToken cancellationToken = default);
    Task UpdateAccountStatusAsync(Guid accountId, ConnectedAccountStatus status, string? lastError = null, CancellationToken cancellationToken = default);

    // Email Threads
    Task<EmailThread?> FindThreadByProviderIdAsync(Guid connectedAccountId, string providerThreadId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmailThread>> GetThreadsByApplicationAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken = default);
    Task<EmailThread> GetOrCreateThreadAsync(EmailThread thread, CancellationToken cancellationToken = default);
    Task LinkThreadToApplicationAsync(Guid userId, Guid threadId, Guid applicationId, CancellationToken cancellationToken = default);

    // Email Messages (idempotent ingestion & classification)
    Task<bool> MessageExistsAsync(Guid connectedAccountId, string providerMessageId, CancellationToken cancellationToken = default);
    Task<EmailMessage?> GetMessageByIdAsync(Guid userId, Guid messageId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmailMessage>> GetMessagesByThreadAsync(Guid userId, Guid threadId, CancellationToken cancellationToken = default);
    Task AddMessageAsync(EmailMessage message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves messages requiring user confirmation via partial index WHERE match_status IN ('ambiguous', 'unmatched').
    /// </summary>
    Task<IReadOnlyList<EmailMessage>> GetMessagesNeedingReviewAsync(Guid userId, int limit = 50, CancellationToken cancellationToken = default);

    Task UpdateMessageClassificationAsync(
        Guid messageId,
        EmailClassification classification,
        decimal confidence,
        ExtractedEmailEntities? extracted,
        DateTimeOffset processedAt,
        CancellationToken cancellationToken = default);

    Task UpdateMessageMatchStatusAsync(
        Guid messageId,
        EmailMatchStatus matchStatus,
        decimal? matchConfidence,
        CancellationToken cancellationToken = default);

    // Ambiguous Match Candidates
    Task ReplaceMatchCandidatesAsync(Guid messageId, IEnumerable<EmailMatchCandidate> candidates, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmailMatchCandidate>> GetMatchCandidatesAsync(Guid messageId, CancellationToken cancellationToken = default);

    // Historical Mailbox Import Jobs (FR-7.6)
    Task<ImportJob?> GetImportJobByIdAsync(Guid userId, Guid importJobId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ImportJob>> GetImportJobsForUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task AddImportJobAsync(ImportJob importJob, CancellationToken cancellationToken = default);
    Task<ImportJob?> TryClaimNextImportJobAsync(CancellationToken cancellationToken = default);
    Task UpdateImportJobProgressAsync(
        Guid importJobId,
        ImportJobStatus status,
        int progress,
        int foundCount,
        string? error = null,
        DateTimeOffset? finishedAt = null,
        CancellationToken cancellationToken = default);

    // Retention Policy (Section 7)
    /// <summary>
    /// Nulls snippet and extracted JSON on messages older than each user's snippet_retention_days while keeping tracker metadata intact.
    /// </summary>
    Task<int> PurgeExpiredSnippetsAsync(DateTimeOffset nowUtc, CancellationToken cancellationToken = default);
}
