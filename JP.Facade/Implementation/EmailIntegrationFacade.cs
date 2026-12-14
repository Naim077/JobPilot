using JP.DataAccess.Interface;
using JP.Entities.Email;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using JP.Facade.Common;
using JP.Facade.Interface;

namespace JP.Facade.Implementation;

public sealed class EmailIntegrationFacade : IEmailIntegrationFacade
{
    private const decimal AutoApplyStatusConfidenceThreshold = 0.80m;
    private readonly IUnitOfWork _uow;

    public EmailIntegrationFacade(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<FacadeResult<IReadOnlyList<ConnectedAccount>>> GetConnectedAccountsAsync(Guid userId, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<ConnectedAccount>>.Success(await _uow.Emails.GetConnectedAccountsForUserAsync(userId, cancellationToken));

    public async Task<FacadeResult<ConnectedAccount>> ConnectAccountAsync(ConnectedAccount account, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(account.UserId, nameof(account.UserId))
            .Required(account.ProviderAccountId, nameof(account.ProviderAccountId), 255)
            .ValidEmail(account.EmailAddress, nameof(account.EmailAddress), required: true);

        if (account.AccessTokenEnc.Length == 0)
            v.AddError(nameof(account.AccessTokenEnc), "Encrypted OAuth access token is required.");

        if (v.HasErrors)
            return v.ToResult(account);

        await _uow.Emails.UpsertConnectedAccountAsync(account, cancellationToken);
        await _uow.Operations.WriteAuditLogAsync(
            account.UserId,
            AuditActor.User,
            "connected_account.linked",
            "connected_accounts",
            account.ProviderAccountId,
            new AuditPayload { Summary = $"Connected {account.Provider} mailbox '{account.EmailAddress}'" },
            cancellationToken: cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<ConnectedAccount>.Success(account);
    }

    public async Task<FacadeResult> RevokeAccountAsync(Guid userId, Guid accountId, CancellationToken cancellationToken = default)
    {
        var account = await _uow.Emails.GetConnectedAccountByIdAsync(accountId, cancellationToken);
        if (account is null || account.UserId != userId)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Connected mailbox account not found.");

        await _uow.Emails.UpdateAccountStatusAsync(accountId, ConnectedAccountStatus.Revoked, "Revoked by user", cancellationToken);
        await _uow.Operations.WriteAuditLogAsync(
            userId,
            AuditActor.User,
            "connected_account.revoked",
            "connected_accounts",
            accountId.ToString(),
            cancellationToken: cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<EmailMessage>> IngestMessageAsync(
        EmailThread thread,
        EmailMessage message,
        CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(message.UserId, nameof(message.UserId))
            .NotEmpty(message.ConnectedAccountId, nameof(message.ConnectedAccountId))
            .Required(message.ProviderMessageId, nameof(message.ProviderMessageId), 255)
            .Required(thread.ProviderThreadId, nameof(thread.ProviderThreadId), 255)
            .ValidEmail(message.FromAddress, nameof(message.FromAddress), required: true);

        if (v.HasErrors)
            return v.ToResult(message);

        if (await _uow.Emails.MessageExistsAsync(message.ConnectedAccountId, message.ProviderMessageId, cancellationToken))
            return FacadeResult<EmailMessage>.Failure(FacadeErrorCode.Duplicate, "Message has already been ingested.");

        if (message.Snippet is { Length: > 300 })
            message.Snippet = message.Snippet[..300];

        var resolvedThread = await _uow.Emails.GetOrCreateThreadAsync(thread, cancellationToken);
        message.ThreadId = resolvedThread.Id;

        if (resolvedThread.ApplicationId.HasValue)
        {
            message.MatchStatus = EmailMatchStatus.Matched;
            message.MatchConfidence = 1.000m;
        }

        await _uow.Emails.AddMessageAsync(message, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<EmailMessage>.Success(message);
    }

    public async Task<FacadeResult> ApplyClassificationAsync(
        Guid messageId,
        EmailClassification classification,
        decimal confidence,
        ExtractedEmailEntities? extracted,
        CancellationToken cancellationToken = default)
    {
        if (confidence < 0m || confidence > 1m)
            return FacadeResult.Failure(FacadeErrorCode.ValidationFailed, "Confidence must be between 0.000 and 1.000.");

        await _uow.Emails.UpdateMessageClassificationAsync(
            messageId,
            classification,
            Math.Round(confidence, 3),
            extracted,
            DateTimeOffset.UtcNow,
            cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<IReadOnlyList<EmailMessage>>> GetMessagesNeedingReviewAsync(
        Guid userId,
        int limit = 50,
        CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<EmailMessage>>.Success(await _uow.Emails.GetMessagesNeedingReviewAsync(userId, limit, cancellationToken));

    public async Task<FacadeResult> ConfirmMessageApplicationMatchAsync(
        Guid userId,
        Guid messageId,
        Guid applicationId,
        CancellationToken cancellationToken = default)
    {
        var message = await _uow.Emails.GetMessageByIdAsync(userId, messageId, cancellationToken);
        if (message is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Email message not found.");

        var app = await _uow.Applications.GetDetailsAsync(userId, applicationId, cancellationToken);
        if (app is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Target application not found.");

        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            await _uow.Emails.LinkThreadToApplicationAsync(userId, message.ThreadId, applicationId, cancellationToken);
            await _uow.Emails.UpdateMessageMatchStatusAsync(messageId, EmailMatchStatus.Matched, 1.000m, cancellationToken);

            if (message.Classification.HasValue && (message.ClassificationConfidence ?? 0m) >= AutoApplyStatusConfidenceThreshold)
            {
                var mappedStatus = MapClassificationToApplicationStatus(message.Classification.Value);
                if (mappedStatus.HasValue && mappedStatus.Value != app.Status)
                {
                    await _uow.Applications.TransitionStatusAsync(
                        userId,
                        applicationId,
                        mappedStatus.Value,
                        EventActor.MailMonitor,
                        $"email.{message.Classification.Value.ToString().ToLowerInvariant()}",
                        new ApplicationEventPayload { MessageId = messageId },
                        cancellationToken: cancellationToken);
                }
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

    public async Task<FacadeResult<IReadOnlyList<ImportJob>>> GetMailboxImportJobsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<ImportJob>>.Success(
            await _uow.Emails.GetImportJobsForUserAsync(userId, cancellationToken));

    public async Task<FacadeResult<ImportJob?>> ClaimNextMailboxImportJobAsync(
        CancellationToken cancellationToken = default)
        => FacadeResult<ImportJob?>.Success(
            await _uow.Emails.TryClaimNextImportJobAsync(cancellationToken));

    public async Task<FacadeResult> UpdateMailboxImportJobProgressAsync(
        Guid importJobId,
        ImportJobStatus status,
        int progress,
        int foundCount,
        string? error = null,
        DateTimeOffset? finishedAt = null,
        CancellationToken cancellationToken = default)
    {
        if (importJobId == Guid.Empty)
            return FacadeResult.Failure(FacadeErrorCode.ValidationFailed, "ImportJobId is required.");

        await _uow.Emails.UpdateImportJobProgressAsync(
            importJobId, status, progress, foundCount, error, finishedAt, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> UpdateMailboxOAuthTokensAsync(
        Guid accountId,
        byte[] accessTokenEnc,
        byte[]? refreshTokenEnc,
        DateTimeOffset? tokenExpiresAt,
        CancellationToken cancellationToken = default)
    {
        if (accountId == Guid.Empty || accessTokenEnc.Length == 0)
            return FacadeResult.Failure(FacadeErrorCode.ValidationFailed, "AccountId and an encrypted access token are required.");

        await _uow.Emails.UpdateOAuthTokensAsync(
            accountId, accessTokenEnc, refreshTokenEnc, tokenExpiresAt, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> MarkMailboxAccountNeedsReconnectAsync(
        Guid accountId,
        string reason,
        CancellationToken cancellationToken = default)
    {
        if (accountId == Guid.Empty)
            return FacadeResult.Failure(FacadeErrorCode.ValidationFailed, "AccountId is required.");

        await _uow.Emails.UpdateAccountStatusAsync(
            accountId, ConnectedAccountStatus.Error, reason, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> UpdateMailboxSyncStateAsync(
        Guid accountId,
        DateTimeOffset syncedAt,
        CancellationToken cancellationToken = default)
    {
        await _uow.Emails.UpdateSyncStateAsync(
            accountId,
            syncCursor: null,
            syncedAt: syncedAt,
            lastError: null,
            cancellationToken: cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<int>> QueueDueMailboxSyncJobsAsync(
        DateTimeOffset dueBeforeUtc,
        CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        var dueAccounts = await _uow.Emails.GetActiveAccountsDueForSyncAsync(dueBeforeUtc, cancellationToken);
        var queuedCount = 0;

        foreach (var account in dueAccounts.Where(a => a.Provider == EmailProvider.Google))
        {
            var accountJobs = (await _uow.Emails.GetImportJobsForUserAsync(account.UserId, cancellationToken))
                .Where(job => job.ConnectedAccountId == account.Id)
                .ToList();

            if (accountJobs.Any(job =>
                    job.Status == ImportJobStatus.Queued ||
                    job.Status == ImportJobStatus.Running))
            {
                continue;
            }

            // Avoid retry storms for a mailbox whose last automatic run failed.
            if (accountJobs.Any(job =>
                    job.Status == ImportJobStatus.Failed &&
                    job.CreatedAt >= now.AddMinutes(-15)))
            {
                continue;
            }

            var rangeFrom = account.LastSyncAt?.AddMinutes(-3) ?? now.AddDays(-30);
            if (rangeFrom >= now)
                rangeFrom = now.AddMinutes(-3);

            await _uow.Emails.AddImportJobAsync(new ImportJob
            {
                Id = Guid.CreateVersion7(),
                UserId = account.UserId,
                ConnectedAccountId = account.Id,
                Kind = ImportJobKind.MailboxHistory,
                RangeFrom = rangeFrom,
                RangeTo = now,
                Status = ImportJobStatus.Queued
            }, cancellationToken);

            queuedCount++;
        }

        if (queuedCount > 0)
            await _uow.SaveChangesAsync(cancellationToken);

        return FacadeResult<int>.Success(queuedCount);
    }

    public async Task<FacadeResult<ImportJob>> StartMailboxImportAsync(ImportJob importJob, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(importJob.UserId, nameof(importJob.UserId))
            .NotEmpty(importJob.ConnectedAccountId, nameof(importJob.ConnectedAccountId));

        if (importJob.RangeTo <= importJob.RangeFrom)
            v.AddError(nameof(importJob.RangeTo), "RangeTo must be later than RangeFrom.");

        if (v.HasErrors)
            return v.ToResult(importJob);

        var account = await _uow.Emails.GetConnectedAccountByIdAsync(importJob.ConnectedAccountId, cancellationToken);
        if (account is null || account.UserId != importJob.UserId)
            return FacadeResult<ImportJob>.Failure(FacadeErrorCode.NotFound, "Connected mailbox account was not found.");

        if (account.Status != ConnectedAccountStatus.Active)
            return FacadeResult<ImportJob>.Failure(FacadeErrorCode.Conflict, "Connected mailbox account is not active.");

        await _uow.Emails.AddImportJobAsync(importJob, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<ImportJob>.Success(importJob);
    }

    public async Task<FacadeResult<int>> PurgeExpiredSnippetsAsync(CancellationToken cancellationToken = default)
        => FacadeResult<int>.Success(await _uow.Emails.PurgeExpiredSnippetsAsync(DateTimeOffset.UtcNow, cancellationToken));

    private static ApplicationStatus? MapClassificationToApplicationStatus(EmailClassification classification) => classification switch
    {
        EmailClassification.Confirmation or EmailClassification.Acknowledgment => ApplicationStatus.Acknowledged,
        EmailClassification.InfoRequest or EmailClassification.AssessmentInvite => ApplicationStatus.UnderReview,
        EmailClassification.InterviewInvite or EmailClassification.CallRequest => ApplicationStatus.InterviewScheduled,
        EmailClassification.Offer => ApplicationStatus.Offer,
        EmailClassification.Rejection => ApplicationStatus.Rejected,
        _ => null
    };
}
