using JP.Facade.Interface;
using JP.Web.UI.Infrastructure;
using JP.Web.UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.UI.Controllers;

public sealed class DashboardController : AuthorizedControllerBase
{
    private readonly IJobPilotFacade _facade;

    public DashboardController(IJobPilotFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = CurrentUserId;
        var summaryRes = await _facade.Analytics.GetDashboardSummaryAsync(userId, cancellationToken);
        var pausedRes = await _facade.UserSettings.IsAutomationPausedAsync(userId, cancellationToken);
        var queueRes = await _facade.Applications.GetApprovalQueueAsync(userId, cancellationToken);
        var interviewsRes = await _facade.InterviewsAndReminders.GetUpcomingInterviewsAsync(userId, DateTimeOffset.UtcNow.AddDays(14), cancellationToken);
        var notifRes = await _facade.Notifications.GetNotificationsAsync(userId, unreadOnly: false, page: 1, pageSize: 6, cancellationToken);
        var usageRes = await _facade.Operations.GetDailyUsageAsync(userId, CurrentLocalDay, cancellationToken);

        var vm = new DashboardIndexViewModel
        {
            Summary = summaryRes.IsSuccess && summaryRes.Value is not null ? summaryRes.Value : new(0, new Dictionary<JP.Entities.Enums.ApplicationStatus, int>(), 0, 0, 0, 0, 0),
            IsAutomationPaused = pausedRes.IsSuccess && pausedRes.Value,
            ApprovalQueue = queueRes.IsSuccess && queueRes.Value is not null ? queueRes.Value : [],
            UpcomingInterviews = interviewsRes.IsSuccess && interviewsRes.Value is not null ? interviewsRes.Value : [],
            RecentNotifications = notifRes.IsSuccess && notifRes.Value is not null ? notifRes.Value.Items : [],
            TodayUsage = usageRes.IsSuccess ? usageRes.Value : null
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleKillSwitch(bool pause, string? returnUrl, CancellationToken cancellationToken)
    {
        var res = await _facade.UserSettings.SetAutomationPausedAsync(CurrentUserId, pause, CurrentIpAddress, cancellationToken);
        if (res.IsSuccess)
            SetSuccessToast(pause ? "Global automation kill switch ENABLED. All sends paused." : "Automation resumed.");
        else
            SetErrorToast(res);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }
}
