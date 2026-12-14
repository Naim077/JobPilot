using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using JP.Entities.Email;
using JP.Entities.Enums;
using JP.Facade.Interface;
using JP.Web.Service.Email;
using Microsoft.AspNetCore.DataProtection;

namespace JP.Web.Service.Workers;

public sealed class GmailSyncWorker : BackgroundService
{
    private const int PageSize = 100;
    private const int MaximumCandidateMessages = 500;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IDataProtector _tokenProtector;
    private readonly ILogger<GmailSyncWorker> _logger;

    public GmailSyncWorker(
        IServiceScopeFactory scopeFactory,
        IDataProtectionProvider dataProtectionProvider,
        ILogger<GmailSyncWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _tokenProtector = dataProtectionProvider.CreateProtector("JobPilot.OAuthTokens.v1");
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("JobPilot Gmail synchronization worker started. Automatic mailbox polling interval: 5 minutes.");

        var nextAutomaticQueueCheckUtc = DateTimeOffset.MinValue;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var emailFacade = scope.ServiceProvider.GetRequiredService<IJobPilotFacade>().Emails;

                // Periodically enqueue incremental scans for every active Gmail account.
                // The facade skips accounts with a queued/running job and backs off after failures.
                if (DateTimeOffset.UtcNow >= nextAutomaticQueueCheckUtc)
                {
                    var queueResult = await emailFacade.QueueDueMailboxSyncJobsAsync(
                        DateTimeOffset.UtcNow.AddMinutes(-5),
                        stoppingToken);

                    if (!queueResult.IsSuccess)
                        _logger.LogError("Could not queue automatic Gmail sync jobs.");

                    nextAutomaticQueueCheckUtc = DateTimeOffset.UtcNow.AddMinutes(1);
                }

                var claim = await emailFacade.ClaimNextMailboxImportJobAsync(stoppingToken);
                if (!claim.IsSuccess)
                {
                    _logger.LogError("Could not claim a mailbox import job.");
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                    continue;
                }

                if (claim.Value is null)
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                    continue;
                }

                await ProcessJobAsync(claim.Value, emailFacade, scope.ServiceProvider, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in Gmail synchronization worker loop.");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        _logger.LogInformation("JobPilot Gmail synchronization worker stopped.");
    }

    private async Task ProcessJobAsync(
        ImportJob job,
        IEmailIntegrationFacade emailFacade,
        IServiceProvider services,
        CancellationToken cancellationToken)
    {
        var foundCount = 0;
        try
        {
            var account = job.ConnectedAccount;
            if (account is null || account.Id != job.ConnectedAccountId)
                throw new InvalidOperationException("The mailbox account for this import job could not be loaded.");

            if (account.Provider != EmailProvider.Google)
                throw new InvalidOperationException("This worker currently supports Google Gmail accounts only.");

            if (account.Status != ConnectedAccountStatus.Active)
                throw new InvalidOperationException("This mailbox is not active. Reconnect it before importing.");

            var gmailApi = services.GetRequiredService<GmailApiClient>();
            var tokenClient = services.GetRequiredService<GoogleOAuthTokenClient>();
            var classifier = services.GetRequiredService<JobRelatedEmailClassifier>();

            var accessToken = await GetAccessTokenAsync(account, emailFacade, tokenClient, cancellationToken);
            var query = BuildJobRelatedQuery(job.RangeFrom, job.RangeTo);

            GmailMessagePage firstPage;
            try
            {
                firstPage = await gmailApi.ListMessagesAsync(
                    accessToken, query, null, PageSize, cancellationToken);
            }
            catch (GmailApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                accessToken = await RefreshAccessTokenAsync(account, emailFacade, tokenClient, cancellationToken);
                firstPage = await gmailApi.ListMessagesAsync(
                    accessToken, query, null, PageSize, cancellationToken);
            }
            catch (GmailApiException ex) when (ex.StatusCode == HttpStatusCode.Forbidden)
            {
                throw new GmailReauthorizationRequiredException(
                    "Gmail denied access. Reconnect using the Gmail readonly permission.");
            }

            var page = firstPage;
            var candidateCount = 0;
            string? nextPageToken = null;

            do
            {
                foreach (var reference in page.Messages)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    if (candidateCount >= MaximumCandidateMessages)
                        break;

                    candidateCount++;

                    if (string.IsNullOrWhiteSpace(reference.Id) || string.IsNullOrWhiteSpace(reference.ThreadId))
                        continue;

                    if (await ProcessMessageAsync(
                            reference,
                            job,
                            account,
                            accessToken,
                            gmailApi,
                            classifier,
                            emailFacade,
                            tokenClient,
                            cancellationToken))
                    {
                        foundCount++;
                    }

                    if (candidateCount % 10 == 0)
                    {
                        var progress = 10 + (int)(80m * candidateCount / Math.Max(candidateCount, firstPage.ResultSizeEstimate));
                        await emailFacade.UpdateMailboxImportJobProgressAsync(
                            job.Id,
                            ImportJobStatus.Running,
                            Math.Clamp(progress, 10, 95),
                            foundCount,
                            cancellationToken: cancellationToken);
                    }

                    // ProcessMessageAsync may refresh an expired token; use the latest encrypted token for the next message. 
                    accessToken = GetCachedAccessToken(account);
                }

                if (candidateCount >= MaximumCandidateMessages)
                    break;

                nextPageToken = page.NextPageToken;
                if (string.IsNullOrWhiteSpace(nextPageToken))
                    break;

                try
                {
                    page = await gmailApi.ListMessagesAsync(
                        accessToken, query, nextPageToken, PageSize, cancellationToken);
                }
                catch (GmailApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
                {
                    accessToken = await RefreshAccessTokenAsync(account, emailFacade, tokenClient, cancellationToken);
                    page = await gmailApi.ListMessagesAsync(
                        accessToken, query, nextPageToken, PageSize, cancellationToken);
                }
                catch (GmailApiException ex) when (ex.StatusCode == HttpStatusCode.Forbidden)
                {
                    throw new GmailReauthorizationRequiredException(
                        "Gmail denied access to the next message page. Reconnect using the Gmail readonly permission.");
                }
            } while (!string.IsNullOrWhiteSpace(nextPageToken));

            await emailFacade.UpdateMailboxImportJobProgressAsync(
                job.Id,
                ImportJobStatus.Done,
                100,
                foundCount,
                finishedAt: DateTimeOffset.UtcNow,
                cancellationToken: cancellationToken);

            await emailFacade.UpdateMailboxSyncStateAsync(
                account.Id,
                syncedAt: DateTimeOffset.UtcNow,
                cancellationToken: cancellationToken);

            _logger.LogInformation(
                "Mailbox import {ImportJobId} completed. Imported {FoundCount} job-related messages from {CandidateCount} search candidates.",
                job.Id,
                foundCount,
                candidateCount);
        }
        catch (GmailReauthorizationRequiredException ex)
        {
            _logger.LogWarning("Mailbox import {ImportJobId} requires Gmail reauthorization.", job.Id);

            await emailFacade.MarkMailboxAccountNeedsReconnectAsync(
                job.ConnectedAccountId,
                ex.Message,
                cancellationToken);

            await emailFacade.UpdateMailboxImportJobProgressAsync(
                job.Id,
                ImportJobStatus.Failed,
                0,
                foundCount,
                ex.Message,
                DateTimeOffset.UtcNow,
                cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            await emailFacade.UpdateMailboxImportJobProgressAsync(
                job.Id,
                ImportJobStatus.Failed,
                0,
                foundCount,
                "Mailbox import was cancelled because the service is stopping.",
                DateTimeOffset.UtcNow,
                CancellationToken.None);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Mailbox import {ImportJobId} failed.", job.Id);
            await emailFacade.UpdateMailboxImportJobProgressAsync(
                job.Id,
                ImportJobStatus.Failed,
                0,
                foundCount,
                SafeErrorMessage(ex),
                DateTimeOffset.UtcNow,
                cancellationToken);
        }
    }

    private async Task<bool> ProcessMessageAsync(
        GmailMessageReference reference,
        ImportJob job,
        ConnectedAccount account,
        string accessToken,
        GmailApiClient gmailApi,
        JobRelatedEmailClassifier classifier,
        IEmailIntegrationFacade emailFacade,
        GoogleOAuthTokenClient tokenClient,
        CancellationToken cancellationToken)
    {
        GmailMessageResource message;
        try
        {
            message = await gmailApi.GetMessageAsync(accessToken, reference.Id, cancellationToken);
        }
        catch (GmailApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            var refreshedToken = await RefreshAccessTokenAsync(account, emailFacade, tokenClient, cancellationToken);
            message = await gmailApi.GetMessageAsync(refreshedToken, reference.Id, cancellationToken);
        }
        catch (GmailApiException ex) when (ex.StatusCode == HttpStatusCode.Forbidden)
        {
            throw new GmailReauthorizationRequiredException(
                "Gmail denied message access. Reconnect using the Gmail readonly permission.");
        }
        catch (GmailApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            // The message may have been deleted after the list operation.
            return false;
        }

        var receivedAt = GetReceivedAt(message);
        if (receivedAt < job.RangeFrom || receivedAt > job.RangeTo)
            return false;

        // Import only incoming messages. Sent application emails are intentionally excluded from this response inbox.
        if (message.LabelIds.Contains("SENT", StringComparer.OrdinalIgnoreCase))
            return false;

        var headers = message.Payload?.Headers ?? [];
        var fromHeader = GetHeader(headers, "From");
        var fromAddress = ExtractEmailAddress(fromHeader);
        if (string.IsNullOrWhiteSpace(fromAddress))
            return false;

        var subject = GetHeader(headers, "Subject");
        var toAddresses = ExtractEmailAddresses(GetHeader(headers, "To"));
        var bodyText = ExtractText(message.Payload);
        var preview = CleanText(message.Snippet);
        var relevanceText = string.Join(" ", new[] { preview, bodyText }.Where(x => !string.IsNullOrWhiteSpace(x)));

        var decision = classifier.Classify(subject, relevanceText);
        if (!decision.IsRelevant || decision.Classification is null)
            return false;

        var thread = new EmailThread
        {
            Id = Guid.CreateVersion7(),
            UserId = job.UserId,
            ConnectedAccountId = account.Id,
            ProviderThreadId = message.ThreadId,
            Subject = subject,
            LastMessageAt = receivedAt
        };

        var email = new EmailMessage
        {
            Id = Guid.CreateVersion7(),
            UserId = job.UserId,
            ConnectedAccountId = account.Id,
            ProviderMessageId = message.Id,
            Direction = MessageDirection.Inbound,
            FromAddress = fromAddress,
            ToAddresses = toAddresses,
            Subject = string.IsNullOrWhiteSpace(subject) ? null : subject.Trim(),
            Snippet = Truncate(string.IsNullOrWhiteSpace(preview) ? bodyText : preview, 300),
            ReceivedAt = receivedAt,
            Classification = decision.Classification,
            ClassificationConfidence = decision.Confidence,
            ProcessedAt = DateTimeOffset.UtcNow
        };

        var result = await emailFacade.IngestMessageAsync(thread, email, cancellationToken);
        return result.IsSuccess;
    }

    private async Task<string> GetAccessTokenAsync(
        ConnectedAccount account,
        IEmailIntegrationFacade emailFacade,
        GoogleOAuthTokenClient tokenClient,
        CancellationToken cancellationToken)
    {
        if (account.TokenExpiresAt.HasValue &&
            account.TokenExpiresAt.Value <= DateTimeOffset.UtcNow.AddMinutes(2))
        {
            return await RefreshAccessTokenAsync(account, emailFacade, tokenClient, cancellationToken);
        }

        try
        {
            return Encoding.UTF8.GetString(_tokenProtector.Unprotect(account.AccessTokenEnc));
        }
        catch (CryptographicException)
        {
            throw new GmailReauthorizationRequiredException(
                "The mailbox token cannot be decrypted by the shared JobPilot key ring. Reconnect the mailbox.");
        }
    }

    private async Task<string> RefreshAccessTokenAsync(
        ConnectedAccount account,
        IEmailIntegrationFacade emailFacade,
        GoogleOAuthTokenClient tokenClient,
        CancellationToken cancellationToken)
    {
        if (account.RefreshTokenEnc is not { Length: > 0 })
        {
            throw new GmailReauthorizationRequiredException(
                "The Gmail access token expired and no refresh token is stored. Reconnect Gmail with offline access.");
        }

        string refreshToken;
        try
        {
            refreshToken = Encoding.UTF8.GetString(_tokenProtector.Unprotect(account.RefreshTokenEnc));
        }
        catch (CryptographicException)
        {
            throw new GmailReauthorizationRequiredException(
                "The Gmail refresh token cannot be decrypted. Reconnect the mailbox.");
        }

        GoogleOAuthTokenResponse refreshed;
        try
        {
            refreshed = await tokenClient.RefreshAsync(refreshToken, cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            throw new GmailReauthorizationRequiredException(ex.Message);
        }

        var accessTokenEnc = _tokenProtector.Protect(Encoding.UTF8.GetBytes(refreshed.AccessToken));
        byte[]? refreshTokenEnc = account.RefreshTokenEnc;

        if (!string.IsNullOrWhiteSpace(refreshed.RefreshToken))
        {
            refreshTokenEnc = _tokenProtector.Protect(Encoding.UTF8.GetBytes(refreshed.RefreshToken));
            account.RefreshTokenEnc = refreshTokenEnc;
        }

        account.AccessTokenEnc = accessTokenEnc;
        account.TokenExpiresAt = DateTimeOffset.UtcNow.AddSeconds(Math.Max(60, refreshed.ExpiresIn));

        var update = await emailFacade.UpdateMailboxOAuthTokensAsync(
            account.Id,
            accessTokenEnc,
            refreshTokenEnc,
            account.TokenExpiresAt.Value,
            cancellationToken);

        if (!update.IsSuccess)
            throw new InvalidOperationException("The refreshed Gmail token could not be saved.");

        return refreshed.AccessToken;
    }

    private static string BuildJobRelatedQuery(DateTimeOffset from, DateTimeOffset to)
    {
        // Gmail search dates are interpreted in Pacific Time. Widen the query by one day on both
        // sides, then apply exact UTC range checks to each message after retrieval.
        var after = from.UtcDateTime.Date.AddDays(-1).ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);
        var before = to.UtcDateTime.Date.AddDays(1).ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);

        const string jobTerms =
            "{subject:application subject:interview subject:recruiter subject:recruitment subject:hiring " +
            "subject:offer subject:assessment subject:position subject:career subject:job " +
            "\"thank you for applying\" \"we received your application\" \"application update\" " +
            "\"job opportunity\" \"coding challenge\" \"technical assessment\" \"shortlisted\" " +
            "\"resume received\" \"cv received\" \"job alert\"}";

        return $"after:{after} before:{before} -in:sent {jobTerms}";
    }

    private string GetCachedAccessToken(ConnectedAccount account)
    {
        try
        {
            return Encoding.UTF8.GetString(_tokenProtector.Unprotect(account.AccessTokenEnc));
        }
        catch (CryptographicException)
        {
            return string.Empty;
        }
    }

    private static DateTimeOffset GetReceivedAt(GmailMessageResource message)
    {
        if (long.TryParse(message.InternalDate, NumberStyles.Integer, CultureInfo.InvariantCulture, out var milliseconds))
            return DateTimeOffset.FromUnixTimeMilliseconds(milliseconds);

        var dateHeader = GetHeader(message.Payload?.Headers ?? [], "Date");
        if (DateTimeOffset.TryParse(dateHeader, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed))
            return parsed;

        return DateTimeOffset.MinValue;
    }

    private static string? GetHeader(IReadOnlyList<GmailMessageHeader> headers, string name)
        => headers.FirstOrDefault(h => string.Equals(h.Name, name, StringComparison.OrdinalIgnoreCase))?.Value;

    private static string? ExtractEmailAddress(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var match = Regex.Match(value, @"<(?<email>[^<>]+)>");
        var candidate = match.Success ? match.Groups["email"].Value : value.Trim();

        try
        {
            return new MailAddress(candidate).Address;
        }
        catch (FormatException)
        {
            return null;
        }
    }

    private static List<string> ExtractEmailAddresses(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return [];

        return Regex.Matches(value, @"[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}", RegexOptions.IgnoreCase)
            .Cast<Match>()
            .Select(m => m.Value)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static string ExtractText(GmailMessagePart? part)
    {
        if (part is null)
            return string.Empty;

        var builder = new StringBuilder();
        AppendPartText(part, builder);
        return CleanText(builder.ToString());
    }

    private static void AppendPartText(GmailMessagePart part, StringBuilder builder)
    {
        if (!string.IsNullOrWhiteSpace(part.FileName))
            return; // Attachments are not needed to classify application correspondence.

        var mimeType = part.MimeType ?? string.Empty;

        if (part.Body?.Data is { Length: > 0 } data &&
            (mimeType.Equals("text/plain", StringComparison.OrdinalIgnoreCase) ||
             mimeType.Equals("text/html", StringComparison.OrdinalIgnoreCase)))
        {
            var decoded = DecodeBase64Url(data);

            if (mimeType.Equals("text/html", StringComparison.OrdinalIgnoreCase))
                decoded = Regex.Replace(decoded, "<[^>]+>", " ");

            builder.Append(' ').Append(WebUtility.HtmlDecode(decoded));
        }

        foreach (var child in part.Parts)
            AppendPartText(child, builder);
    }

    private static string DecodeBase64Url(string value)
    {
        var normalized = value.Replace('-', '+').Replace('_', '/');
        normalized = normalized.PadRight(normalized.Length + ((4 - normalized.Length % 4) % 4), '=');

        try
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(normalized));
        }
        catch (FormatException)
        {
            return string.Empty;
        }
    }

    private static string CleanText(string? value)
        => string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : Regex.Replace(value, @"\s+", " ").Trim();

    private static string Truncate(string value, int maxLength)
        => value.Length <= maxLength ? value : value[..maxLength];

    private static string SafeErrorMessage(Exception ex)
        => ex is GmailApiException apiException
            ? $"Gmail API request failed with HTTP {(int)apiException.StatusCode}."
            : ex is GmailReauthorizationRequiredException
                ? ex.Message
                : "Mailbox import failed. Check the Web Service logs for details.";
}

public sealed class GmailReauthorizationRequiredException : Exception
{
    public GmailReauthorizationRequiredException(string message) : base(message) { }
}
