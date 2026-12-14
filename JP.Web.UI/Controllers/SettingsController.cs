using System.Text.Json;
using System.Text.Json.Serialization;
using JP.Entities.Identity;
using JP.Facade.Interface;
using JP.Web.UI.Infrastructure;
using JP.Web.UI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.UI.Controllers;

public sealed class SettingsController : AuthorizedControllerBase
{
    private readonly IJobPilotFacade _facade;
    private readonly SignInManager<AppUser> _signInManager;

    public SettingsController(IJobPilotFacade facade, SignInManager<AppUser> signInManager)
    {
        _facade = facade;
        _signInManager = signInManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        var userRes = await _facade.UserSettings.GetUserWithSettingsAsync(CurrentUserId, cancellationToken);
        var settingsRes = await _facade.UserSettings.GetSettingsAsync(CurrentUserId, cancellationToken);
        var auditRes = await _facade.Operations.QueryAuditLogsAsync(CurrentUserId, page: page, pageSize: 25, cancellationToken: cancellationToken);
        var usageRes = await _facade.Operations.GetUsageHistoryAsync(CurrentUserId, CurrentLocalDay.AddDays(-14), CurrentLocalDay, cancellationToken);

        var s = settingsRes.Value;
        return View(new SettingsIndexViewModel
        {
            User = userRes.Value,
            SettingsForm = new UserSettingsFormModel
            {
                AutomationPaused = s?.AutomationPaused ?? false,
                DefaultMode = s?.DefaultMode ?? JP.Entities.Enums.AutomationMode.Review,
                DailyEmailCap = s?.DailyEmailCap ?? 20,
                MinSendGapSeconds = s?.MinSendGapSeconds ?? 120,
                QuietHoursStart = s?.QuietHoursStart,
                QuietHoursEnd = s?.QuietHoursEnd,
                DigestFrequency = s?.DigestFrequency ?? JP.Entities.Enums.DigestFrequency.Daily,
                SnippetRetentionDays = s?.SnippetRetentionDays ?? 90,
                StoreFullBodies = s?.StoreFullBodies ?? false
            },
            AuditLogs = auditRes.Value ?? new([], 0, page, 25),
            UsageHistory = usageRes.Value ?? []
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSettings(UserSettingsFormModel form, CancellationToken cancellationToken)
    {
        var entity = new UserSettings
        {
            UserId = CurrentUserId,
            AutomationPaused = form.AutomationPaused,
            DefaultMode = form.DefaultMode,
            DailyEmailCap = form.DailyEmailCap,
            MinSendGapSeconds = form.MinSendGapSeconds,
            QuietHoursStart = form.QuietHoursStart,
            QuietHoursEnd = form.QuietHoursEnd,
            DigestFrequency = form.DigestFrequency,
            SnippetRetentionDays = form.SnippetRetentionDays,
            StoreFullBodies = form.StoreFullBodies
        };

        var res = await _facade.UserSettings.SaveSettingsAsync(entity, CurrentIpAddress, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Safety & automation settings saved.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ExportData(CancellationToken cancellationToken)
    {
        var res = await _facade.Analytics.ExportUserDataAsync(CurrentUserId, cancellationToken);
        if (res.IsFailure || res.Value is null)
        {
            SetErrorToast(res);
            return RedirectToAction(nameof(Index));
        }

        var json = JsonSerializer.SerializeToUtf8Bytes(res.Value, new JsonSerializerOptions
        {
            WriteIndented = true,
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        });

        return File(json, "application/json", $"jobpilot-export-{DateTime.UtcNow:yyyyMMdd-HHmm}.json");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SoftDeleteAccount(CancellationToken cancellationToken)
    {
        var res = await _facade.UserSettings.SoftDeleteAccountAsync(CurrentUserId, CurrentIpAddress, cancellationToken);
        if (res.IsFailure)
        {
            SetErrorToast(res);
            return RedirectToAction(nameof(Index));
        }

        await _signInManager.SignOutAsync();
        return RedirectToAction("Login", "Account");
    }
}
