using JP.DataAccess.Interface;
using JP.Entities.Email;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace JP.DataAccess.Implementation;

/// <summary>
/// EF Core 10 implementation for Module F (Email Integration, OAuth Accounts, Classification &amp; Retention).
/// </summary>
public sealed class EmailRepository : IEmailRepository
{
    private readonly ApplicationDbContext _context;

    public EmailRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ConnectedAccount?> GetConnectedAccountByIdAsync(Guid accountId, CancellationToken cancellationToken = default)
        => await _context.ConnectedAccounts
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.Id == accountId, cancellationToken);

    public async Task<IReadOnlyList<ConnectedAccount>> GetConnectedAccountsForUserAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.ConnectedAccounts
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ConnectedAccount>> GetActiveAccountsDueForSyncAsync(
        DateTimeOffset thresholdUtc,
        CancellationToken cancellationToken = default)
        => await _context.ConnectedAccounts
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => a.Status == ConnectedAccountStatus.Active
                        && (a.LastSyncAt == null || a.LastSyncAt <= thresholdUtc))
            .OrderBy(a => a.LastSyncAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ConnectedAccount>> GetAccountsWithExpiringWatchAsync(
        DateTimeOffset expiresBeforeUtc,
        CancellationToken cancellationToken = default)
        => await _context.ConnectedAccounts
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => a.Status == ConnectedAccountStatus.Active
                        && a.WatchExpiresAt != null
                        && a.WatchExpiresAt <= expiresBeforeUtc)
            .OrderBy(a => a.WatchExpiresAt)
            .ToListAsync(cancellationToken);

    public async Task UpsertConnectedAccountAsync(ConnectedAccount account, CancellationToken cancellationToken = default)
    {
        var existing = await _context.ConnectedAccounts
            .FirstOrDefaultAsync(
                a => a.UserId == account.UserId
                     && a.Provider == account.Provider
                     && a.ProviderAccountId == account.ProviderAccountId,
                cancellationToken);

        if (existing is null)
        {
            await _context.ConnectedAccounts.AddAsync(account, cancellationToken);
            return;
        }

        // Return the persisted account ID to callers so follow-up import jobs reference the existing row.
        account.Id = existing.Id;
        existing.EmailAddress = account.EmailAddress;
        existing.Scopes = account.Scopes;
        existing.AccessTokenEnc = account.AccessTokenEnc;
        // A reconnect with no refresh token must clear an older token encrypted by a previous key ring.
        existing.RefreshTokenEnc = account.RefreshTokenEnc;
        existing.TokenExpiresAt = account.TokenExpiresAt;
        existing.Status = ConnectedAccountStatus.Active;
        existing.LastError = null;
    }

    public async Task UpdateOAuthTokensAsync(
        Guid accountId,
        byte[] accessTokenEnc,
        byte[]? refreshTokenEnc,
        DateTimeOffset? tokenExpiresAt,
        CancellationToken cancellationToken = default)
    {
        var account = await _context.ConnectedAccounts
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.Id == accountId, cancellationToken);

        if (account is null)
        {
            return;
        }

        account.AccessTokenEnc = accessTokenEnc;
        if (refreshTokenEnc is { Length: > 0 })
        {
            account.RefreshTokenEnc = refreshTokenEnc;
        }
        account.TokenExpiresAt = tokenExpiresAt;
    }

    public async Task UpdateSyncStateAsync(
        Guid accountId,
        string? syncCursor,
        DateTimeOffset syncedAt,
        DateTimeOffset? watchExpiresAt = null,
        string? lastError = null,
        CancellationToken cancellationToken = default)
    {
        await _context.ConnectedAccounts
            .IgnoreQueryFilters()
            .Where(a => a.Id == accountId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(a => a.SyncCursor, syncCursor)
                    .SetProperty(a => a.LastSyncAt, syncedAt)
                    .SetProperty(a => a.WatchExpiresAt, a => watchExpiresAt ?? a.WatchExpiresAt)
                    .SetProperty(a => a.LastError, lastError),
                cancellationToken);
    }

    public async Task UpdateAccountStatusAsync(
        Guid accountId,
        ConnectedAccountStatus status,
        string? lastError = null,
        CancellationToken cancellationToken = default)
    {
        await _context.ConnectedAccounts
            .IgnoreQueryFilters()
            .Where(a => a.Id == accountId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(a => a.Status, status)
                    .SetProperty(a => a.LastError, lastError),
                cancellationToken);
    }

    public async Task<EmailThread?> FindThreadByProviderIdAsync(
        Guid connectedAccountId,
        string providerThreadId,
        CancellationToken cancellationToken = default)
        => await _context.EmailThreads
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(
                t => t.ConnectedAccountId == connectedAccountId && t.ProviderThreadId == providerThreadId,
                cancellationToken);

    public async Task<IReadOnlyList<EmailThread>> GetThreadsByApplicationAsync(
        Guid userId,
        Guid applicationId,
        CancellationToken cancellationToken = default)
        => await _context.EmailThreads
            .AsNoTracking()
            .Include(t => t.Messages.OrderBy(m => m.ReceivedAt))
            .Where(t => t.UserId == userId && t.ApplicationId == applicationId)
            .OrderByDescending(t => t.LastMessageAt)
            .ToListAsync(cancellationToken);

    public async Task<EmailThread> GetOrCreateThreadAsync(EmailThread thread, CancellationToken cancellationToken = default)
    {
        var existing = await _context.EmailThreads
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(
                t => t.ConnectedAccountId == thread.ConnectedAccountId
                     && t.ProviderThreadId == thread.ProviderThreadId,
                cancellationToken);

        if (existing is not null)
        {
            if (thread.LastMessageAt > existing.LastMessageAt)
            {
                existing.LastMessageAt = thread.LastMessageAt;
            }
            return existing;
        }

        await _context.EmailThreads.AddAsync(thread, cancellationToken);
        return thread;
    }

    public async Task LinkThreadToApplicationAsync(
        Guid userId,
        Guid threadId,
        Guid applicationId,
        CancellationToken cancellationToken = default)
    {
        await _context.EmailThreads
            .Where(t => t.UserId == userId && t.Id == threadId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(t => t.ApplicationId, applicationId),
                cancellationToken);
    }

    public async Task<bool> MessageExistsAsync(
        Guid connectedAccountId,
        string providerMessageId,
        CancellationToken cancellationToken = default)
        => await _context.EmailMessages
            .IgnoreQueryFilters()
            .AnyAsync(
                m => m.ConnectedAccountId == connectedAccountId && m.ProviderMessageId == providerMessageId,
                cancellationToken);

    public async Task<EmailMessage?> GetMessageByIdAsync(Guid userId, Guid messageId, CancellationToken cancellationToken = default)
        => await _context.EmailMessages
            .AsNoTracking()
            .Include(m => m.Thread)
            .Include(m => m.MatchCandidates)
            .ThenInclude(c => c.Application)
            .ThenInclude(a => a.Company)
            .FirstOrDefaultAsync(m => m.UserId == userId && m.Id == messageId, cancellationToken);

    public async Task<IReadOnlyList<EmailMessage>> GetMessagesByThreadAsync(
        Guid userId,
        Guid threadId,
        CancellationToken cancellationToken = default)
        => await _context.EmailMessages
            .AsNoTracking()
            .Where(m => m.UserId == userId && m.ThreadId == threadId)
            .OrderBy(m => m.ReceivedAt)
            .ToListAsync(cancellationToken);

    public async Task AddMessageAsync(EmailMessage message, CancellationToken cancellationToken = default)
        => await _context.EmailMessages.AddAsync(message, cancellationToken);

    public async Task<IReadOnlyList<EmailMessage>> GetMessagesNeedingReviewAsync(
        Guid userId,
        int limit = 50,
        CancellationToken cancellationToken = default)
    {
        var take = Math.Clamp(limit, 1, 200);
        return await _context.EmailMessages
            .AsNoTracking()
            .Include(m => m.MatchCandidates)
            .ThenInclude(c => c.Application)
            .ThenInclude(a => a.Company)
            .Where(m => m.UserId == userId
                        && (m.MatchStatus == EmailMatchStatus.Ambiguous || m.MatchStatus == EmailMatchStatus.Unmatched))
            .OrderByDescending(m => m.ReceivedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateMessageClassificationAsync(
        Guid messageId,
        EmailClassification classification,
        decimal confidence,
        ExtractedEmailEntities? extracted,
        DateTimeOffset processedAt,
        CancellationToken cancellationToken = default)
    {
        var message = await _context.EmailMessages
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => m.Id == messageId, cancellationToken);

        if (message is null)
        {
            return;
        }

        message.Classification = classification;
        message.ClassificationConfidence = confidence;
        message.Extracted = extracted;
        message.ProcessedAt = processedAt;
    }

    public async Task UpdateMessageMatchStatusAsync(
        Guid messageId,
        EmailMatchStatus matchStatus,
        decimal? matchConfidence,
        CancellationToken cancellationToken = default)
    {
        await _context.EmailMessages
            .IgnoreQueryFilters()
            .Where(m => m.Id == messageId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(m => m.MatchStatus, matchStatus)
                    .SetProperty(m => m.MatchConfidence, matchConfidence),
                cancellationToken);
    }

    public async Task ReplaceMatchCandidatesAsync(
        Guid messageId,
        IEnumerable<EmailMatchCandidate> candidates,
        CancellationToken cancellationToken = default)
    {
        await _context.EmailMatchCandidates
            .IgnoreQueryFilters()
            .Where(c => c.MessageId == messageId)
            .ExecuteDeleteAsync(cancellationToken);

        var list = candidates.ToList();
        if (list.Count > 0)
        {
            await _context.EmailMatchCandidates.AddRangeAsync(list, cancellationToken);
        }
    }

    public async Task<IReadOnlyList<EmailMatchCandidate>> GetMatchCandidatesAsync(
        Guid messageId,
        CancellationToken cancellationToken = default)
        => await _context.EmailMatchCandidates
            .AsNoTracking()
            .Include(c => c.Application)
            .ThenInclude(a => a.Company)
            .Where(c => c.MessageId == messageId)
            .OrderByDescending(c => c.Score)
            .ToListAsync(cancellationToken);

    public async Task<ImportJob?> GetImportJobByIdAsync(Guid userId, Guid importJobId, CancellationToken cancellationToken = default)
        => await _context.ImportJobs
            .AsNoTracking()
            .FirstOrDefaultAsync(j => j.UserId == userId && j.Id == importJobId, cancellationToken);

    public async Task<IReadOnlyList<ImportJob>> GetImportJobsForUserAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.ImportJobs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(j => j.UserId == userId)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task AddImportJobAsync(ImportJob importJob, CancellationToken cancellationToken = default)
        => await _context.ImportJobs.AddAsync(importJob, cancellationToken);

    public async Task<ImportJob?> TryClaimNextImportJobAsync(CancellationToken cancellationToken = default)
    {
        // Read a candidate, then atomically transition it from Queued to Running.
        // The conditional update prevents two Web Service instances from processing the same job.
        var candidateId = await _context.ImportJobs
            .IgnoreQueryFilters()
            .Where(j => j.Status == ImportJobStatus.Queued)
            .OrderBy(j => j.CreatedAt)
            .Select(j => j.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (candidateId == Guid.Empty)
            return null;

        var claimed = await _context.ImportJobs
            .IgnoreQueryFilters()
            .Where(j => j.Id == candidateId && j.Status == ImportJobStatus.Queued)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(j => j.Status, ImportJobStatus.Running)
                    .SetProperty(j => j.Progress, 1)
                    .SetProperty(j => j.Error, (string?)null)
                    .SetProperty(j => j.FinishedAt, (DateTimeOffset?)null),
                cancellationToken);

        if (claimed != 1)
            return null;

        return await _context.ImportJobs
            .IgnoreQueryFilters()
            .Include(j => j.ConnectedAccount)
            .FirstOrDefaultAsync(j => j.Id == candidateId, cancellationToken);
    }

    public async Task UpdateImportJobProgressAsync(
        Guid importJobId,
        ImportJobStatus status,
        int progress,
        int foundCount,
        string? error = null,
        DateTimeOffset? finishedAt = null,
        CancellationToken cancellationToken = default)
    {
        var clampedProgress = Math.Clamp(progress, 0, 100);
        await _context.ImportJobs
            .IgnoreQueryFilters()
            .Where(j => j.Id == importJobId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(j => j.Status, status)
                    .SetProperty(j => j.Progress, clampedProgress)
                    .SetProperty(j => j.FoundCount, foundCount)
                    .SetProperty(j => j.Error, error)
                    .SetProperty(j => j.FinishedAt, finishedAt),
                cancellationToken);
    }

    public async Task<int> PurgeExpiredSnippetsAsync(DateTimeOffset nowUtc, CancellationToken cancellationToken = default)
    {
        // Nulls snippet and extracted payloads older than each user's configured snippet_retention_days
        // while keeping classification, IDs, and timestamps intact for the tracker.
        return await _context.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE m
            SET m.snippet = NULL,
                m.extracted = NULL
            FROM email_messages AS m
            INNER JOIN user_settings AS s ON m.user_id = s.user_id
            WHERE (m.snippet IS NOT NULL OR m.extracted IS NOT NULL)
              AND m.received_at < DATEADD(day, -s.snippet_retention_days, {nowUtc})
            """,
            cancellationToken);
    }
}
