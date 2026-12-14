using System.Security.Claims;
using JP.Facade.Interface;
using JP.Web.UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.UI.ViewComponents;

public sealed class TopBarStatusViewComponent : ViewComponent
{
    private readonly IJobPilotFacade _facade;

    public TopBarStatusViewComponent(IJobPilotFacade facade)
    {
        _facade = facade;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = new TopBarStatusViewModel();
        var userIdStr = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
            return View(model);

        var pausedRes = await _facade.UserSettings.IsAutomationPausedAsync(userId);
        var unreadRes = await _facade.Notifications.GetUnreadCountAsync(userId);
        var approvalsRes = await _facade.Applications.GetApprovalQueueAsync(userId);

        model.IsAutomationPaused = pausedRes.IsSuccess && pausedRes.Value;
        model.UnreadNotifications = unreadRes.IsSuccess ? unreadRes.Value : 0;
        model.PendingApprovals = approvalsRes.IsSuccess && approvalsRes.Value is not null
            ? approvalsRes.Value.Count
            : 0;
        model.DisplayName = HttpContext.User.Identity?.Name ?? "User";

        return View(model);
    }
}
