using System.Text;
using JP.Entities.Enums;
using JP.Entities.Notifications;
using JP.Facade.Interface;
using JP.Web.UI.Infrastructure;
using JP.Web.UI.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.UI.Controllers;

public sealed class NotificationsController : AuthorizedControllerBase
{
    private readonly IJobPilotFacade _facade;
    private readonly IDataProtector _protector;

    public NotificationsController(IJobPilotFacade facade, IDataProtectionProvider dataProtectionProvider)
    {
        _facade = facade;
        _protector = dataProtectionProvider.CreateProtector("JobPilot.NotificationEndpoints.v1");
    }

    [HttpGet]
    public async Task<IActionResult> Index(bool unreadOnly = false, int page = 1, CancellationToken cancellationToken = default)
    {
        var notifRes = await _facade.Notifications.GetNotificationsAsync(CurrentUserId, unreadOnly, page, 25, cancellationToken);
        var channelsRes = await _facade.Notifications.GetChannelsAsync(CurrentUserId, cancellationToken);
        var prefsRes = await _facade.Notifications.GetPreferencesAsync(CurrentUserId, cancellationToken);

        return View(new NotificationsIndexViewModel
        {
            Notifications = notifRes.Value ?? new([], 0, page, 25),
            Channels = channelsRes.Value ?? [],
            Preferences = prefsRes.Value ?? [],
            UnreadOnly = unreadOnly
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken cancellationToken)
    {
        await _facade.Notifications.MarkAsReadAsync(CurrentUserId, id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
    {
        await _facade.Notifications.MarkAllAsReadAsync(CurrentUserId, cancellationToken);
        SetSuccessToast("All notifications marked as read.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveChannel(NotificationChannelType channel, string? endpointPlain, bool isEnabled = true, CancellationToken cancellationToken = default)
    {
        var entity = new NotificationChannel
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            Channel = channel,
            EndpointEnc = string.IsNullOrWhiteSpace(endpointPlain)
                ? null
                : _protector.Protect(Encoding.UTF8.GetBytes(endpointPlain.Trim())),
            IsEnabled = isEnabled
        };

        var res = await _facade.Notifications.SaveChannelAsync(entity, cancellationToken);
        if (res.IsSuccess) SetSuccessToast($"Notification channel '{channel}' saved.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyChannel(NotificationChannelType channel, CancellationToken cancellationToken)
    {
        var res = await _facade.Notifications.VerifyChannelAsync(CurrentUserId, channel, cancellationToken);
        if (res.IsSuccess) SetSuccessToast($"Channel '{channel}' verified.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SavePreference(NotificationType type, NotificationChannelType channel, NotificationDeliveryMode mode, CancellationToken cancellationToken)
    {
        var pref = new NotificationPreference
        {
            UserId = CurrentUserId,
            Type = type,
            Channel = channel,
            Mode = mode
        };

        var res = await _facade.Notifications.SavePreferencesAsync(CurrentUserId, [pref], cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Notification routing preference updated.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }
}
