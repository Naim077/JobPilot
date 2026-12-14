using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using JP.DataAccess.Interface.Models;
using JP.Entities.Email;
using JP.Entities.Enums;
using JP.Facade.Interface;
using JP.Web.UI.Infrastructure;
using JP.Web.UI.Models;
using JP.Web.UI.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace JP.Web.UI.Controllers;

public sealed class EmailIntegrationController : AuthorizedControllerBase
{
    private const string OAuthStateCookie = "JobPilot.GoogleOAuth.State";
    private static readonly TimeSpan OAuthStateLifetime = TimeSpan.FromMinutes(10);

    private readonly IJobPilotFacade _facade;
    private readonly IDataProtector _tokenProtector;
    private readonly IDataProtector _stateProtector;
    private readonly GoogleOAuthClient _googleOAuth;
    private readonly IConfiguration _configuration;

    public EmailIntegrationController(
        IJobPilotFacade facade,
        IDataProtectionProvider dataProtectionProvider,
        GoogleOAuthClient googleOAuth,
        IConfiguration configuration)
    {
        _facade = facade;
        _tokenProtector = dataProtectionProvider.CreateProtector("JobPilot.OAuthTokens.v1");
        _stateProtector = dataProtectionProvider.CreateProtector("JobPilot.GoogleOAuth.State.v1");
        _googleOAuth = googleOAuth;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var accountsRes = await _facade.Emails.GetConnectedAccountsAsync(CurrentUserId, cancellationToken);
        var reviewRes = await _facade.Emails.GetMessagesNeedingReviewAsync(CurrentUserId, 50, cancellationToken);
        var appsRes = await _facade.Applications.GetTrackerAsync(CurrentUserId, new ApplicationTrackerFilter(PageSize: 50), cancellationToken);
        var importJobsRes = await _facade.Emails.GetMailboxImportJobsAsync(CurrentUserId, cancellationToken);

        return View(new EmailIntegrationIndexViewModel
        {
            ConnectedAccounts = accountsRes.Value ?? [],
            MessagesNeedingReview = reviewRes.Value ?? [],
            RecentApplications = appsRes.Value?.Items ?? [],
            ImportJobs = importJobsRes.Value ?? []
        });
    }

    /// <summary>Starts the Google server-side OAuth code flow with offline access.</summary>
    [HttpGet]
    public IActionResult ConnectGoogle()
    {
        try
        {
            var redirectUri = GetGoogleRedirectUri();
            var statePayload = new GoogleOAuthState(
                Nonce: WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32)),
                UserId: CurrentUserId,
                CreatedAtUtc: DateTimeOffset.UtcNow);

            var protectedState = _stateProtector.Protect(JsonSerializer.Serialize(statePayload));

            Response.Cookies.Append(OAuthStateCookie, protectedState, new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                IsEssential = true,
                Path = "/EmailIntegration",
                Expires = DateTimeOffset.UtcNow.Add(OAuthStateLifetime)
            });

            return Redirect(_googleOAuth.BuildAuthorizationUrl(redirectUri, protectedState));
        }
        catch (GoogleOAuthException ex)
        {
            SetErrorToast(ex.Message);
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>Google redirects here with a one-time authorization code.</summary>
    [HttpGet]
    public async Task<IActionResult> GoogleCallback(
        string? code,
        string? state,
        string? error,
        CancellationToken cancellationToken)
    {
        var cookieState = Request.Cookies[OAuthStateCookie];
        Response.Cookies.Delete(OAuthStateCookie, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            IsEssential = true,
            Path = "/EmailIntegration"
        });

        if (!string.IsNullOrWhiteSpace(error))
        {
            SetErrorToast(error == "access_denied"
                ? "Google mailbox authorization was cancelled."
                : "Google could not authorize the JobPilot mailbox connection.");
            return RedirectToAction(nameof(Index));
        }

        if (string.IsNullOrWhiteSpace(code) ||
            string.IsNullOrWhiteSpace(state) ||
            string.IsNullOrWhiteSpace(cookieState) ||
            !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(state),
                Encoding.UTF8.GetBytes(cookieState)))
        {
            SetErrorToast("Google OAuth state validation failed. Please start the connection again.");
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var stateJson = _stateProtector.Unprotect(state);
            var statePayload = JsonSerializer.Deserialize<GoogleOAuthState>(stateJson);

            if (statePayload is null ||
                statePayload.UserId != CurrentUserId ||
                DateTimeOffset.UtcNow - statePayload.CreatedAtUtc > OAuthStateLifetime ||
                statePayload.CreatedAtUtc > DateTimeOffset.UtcNow.AddMinutes(1))
            {
                SetErrorToast("Google OAuth session expired or does not match the signed-in JobPilot user. Please reconnect.");
                return RedirectToAction(nameof(Index));
            }

            var redirectUri = GetGoogleRedirectUri();
            var token = await _googleOAuth.ExchangeCodeAsync(code, redirectUri, cancellationToken);
            var gmailProfile = await _googleOAuth.GetGmailProfileAsync(token.AccessToken, cancellationToken);

            if (string.IsNullOrWhiteSpace(gmailProfile.EmailAddress))
                throw new GoogleOAuthException("Google did not return the Gmail address for this account.");

            // The refresh token is required so JobPilot can keep syncing when the user is offline.
            if (string.IsNullOrWhiteSpace(token.RefreshToken))
                throw new GoogleOAuthException(
                    "Google did not issue a refresh token. Revoke JobPilot's previous Google access and connect again.");

            var scopeList = string.IsNullOrWhiteSpace(token.Scope)
                ? new List<string>
                {
                    "openid",
                    "email",
                    "https://www.googleapis.com/auth/gmail.readonly"
                }
                : token.Scope.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Distinct(StringComparer.Ordinal)
                    .ToList();

            if (!scopeList.Contains("https://www.googleapis.com/auth/gmail.readonly", StringComparer.Ordinal))
                throw new GoogleOAuthException("Gmail readonly permission was not granted. Please authorize the requested Gmail permission.");

            var account = new ConnectedAccount
            {
                Id = Guid.CreateVersion7(),
                UserId = CurrentUserId,
                Provider = EmailProvider.Google,
                ProviderAccountId = gmailProfile.EmailAddress.Trim().ToLowerInvariant(),
                EmailAddress = gmailProfile.EmailAddress.Trim(),
                Scopes = scopeList,
                AccessTokenEnc = _tokenProtector.Protect(Encoding.UTF8.GetBytes(token.AccessToken)),
                RefreshTokenEnc = _tokenProtector.Protect(Encoding.UTF8.GetBytes(token.RefreshToken)),
                TokenExpiresAt = DateTimeOffset.UtcNow.AddSeconds(Math.Clamp(token.ExpiresIn, 60, 86400)),
                Status = ConnectedAccountStatus.Active
            };

            var connectResult = await _facade.Emails.ConnectAccountAsync(account, cancellationToken);
            if (!connectResult.IsSuccess)
            {
                SetErrorToast(connectResult);
                return RedirectToAction(nameof(Index));
            }

            // Queue the first 30-day selective scan immediately. The Web Service worker processes it.
            var now = DateTimeOffset.UtcNow;
            var initialImport = new ImportJob
            {
                Id = Guid.CreateVersion7(),
                UserId = CurrentUserId,
                ConnectedAccountId = account.Id,
                Kind = ImportJobKind.MailboxHistory,
                RangeFrom = now.AddDays(-30),
                RangeTo = now,
                Status = ImportJobStatus.Queued
            };

            var importResult = await _facade.Emails.StartMailboxImportAsync(initialImport, cancellationToken);
            if (!importResult.IsSuccess)
            {
                SetErrorToast(importResult);
                return RedirectToAction(nameof(Index));
            }

            SetSuccessToast($"Gmail connected successfully: {gmailProfile.EmailAddress}. Initial job-related email sync has been queued.");
            return RedirectToAction(nameof(Index));
        }
        catch (GoogleOAuthException ex)
        {
            SetErrorToast(ex.Message);
            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException)
        {
            SetErrorToast("Could not reach Google during mailbox authorization. Please try again.");
            return RedirectToAction(nameof(Index));
        }
        catch (CryptographicException)
        {
            SetErrorToast("JobPilot could not protect the Google OAuth credentials. Check the shared Data Protection key ring.");
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RevokeAccount(Guid id, CancellationToken cancellationToken)
    {
        var res = await _facade.Emails.RevokeAccountAsync(CurrentUserId, id, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Mailbox connection revoked.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StartImport(Guid accountId, int daysBack = 30, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        var job = new ImportJob
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            ConnectedAccountId = accountId,
            Kind = ImportJobKind.MailboxHistory,
            RangeFrom = now.AddDays(-Math.Clamp(daysBack, 1, 365)),
            RangeTo = now,
            Status = ImportJobStatus.Queued
        };

        var res = await _facade.Emails.StartMailboxImportAsync(job, cancellationToken);
        if (res.IsSuccess) SetSuccessToast($"Queued {daysBack}-day historical job-related email scan.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmMatch(Guid messageId, Guid applicationId, CancellationToken cancellationToken)
    {
        var res = await _facade.Emails.ConfirmMessageApplicationMatchAsync(CurrentUserId, messageId, applicationId, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Email thread linked to application.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    private string GetGoogleRedirectUri()
    {
        var configured = _configuration["GoogleOAuth:RedirectUri"];
        if (!string.IsNullOrWhiteSpace(configured))
        {
            if (!Uri.TryCreate(configured, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
            {
                throw new GoogleOAuthException("GoogleOAuth:RedirectUri must be an absolute HTTP/HTTPS URL.");
            }

            return uri.ToString();
        }

        return Url.Action(nameof(GoogleCallback), "EmailIntegration", values: null, protocol: Request.Scheme)
               ?? throw new GoogleOAuthException("Could not create the Google OAuth callback URL.");
    }
}
