using System.Text;
using JP.DataAccess.Interface.Models;
using JP.Entities.Email;
using JP.Entities.Enums;
using JP.Facade.Interface;
using JP.Web.UI.Infrastructure;
using JP.Web.UI.Models;
using JP.Web.UI.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.UI.Controllers;

public sealed class EmailIntegrationController : AuthorizedControllerBase
{
    private readonly IJobPilotFacade _facade;
    private readonly IDataProtector _protector;

    public EmailIntegrationController(IJobPilotFacade facade, IDataProtectionProvider dataProtectionProvider)
    {
        _facade = facade;
        _protector = dataProtectionProvider.CreateProtector("JobPilot.OAuthTokens.v1");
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConnectAccount(ConnectMailboxFormModel form, CancellationToken cancellationToken)
    {
        var accessBytes = _protector.Protect(Encoding.UTF8.GetBytes(form.AccessTokenPlain ?? string.Empty));
        var refreshBytes = string.IsNullOrWhiteSpace(form.RefreshTokenPlain)
            ? null
            : _protector.Protect(Encoding.UTF8.GetBytes(form.RefreshTokenPlain));

        var account = new ConnectedAccount
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            Provider = form.Provider,
            ProviderAccountId = form.ProviderAccountId,
            EmailAddress = form.EmailAddress,
            Scopes = UiFormatters.SplitCsv(form.ScopesCsv),
            AccessTokenEnc = accessBytes,
            RefreshTokenEnc = refreshBytes,
            TokenExpiresAt = DateTimeOffset.UtcNow.AddSeconds(Math.Clamp(form.TokenLifetimeSeconds, 60, 86400)),
            Status = ConnectedAccountStatus.Active
        };

        var res = await _facade.Emails.ConnectAccountAsync(account, cancellationToken);
        if (res.IsSuccess) SetSuccessToast($"Connected mailbox '{form.EmailAddress}'.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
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
        if (res.IsSuccess) SetSuccessToast($"Queued {daysBack}-day historical mailbox scan.");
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
}
