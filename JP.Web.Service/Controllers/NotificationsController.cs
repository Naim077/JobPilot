using JP.DataAccess.Interface.Models;
using JP.Entities.Enums;
using JP.Entities.Notifications;
using JP.Facade.Interface;
using JP.Web.Service.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.Service.Controllers;

[Route("api/v1/notifications")]
public sealed class NotificationsController : ApiControllerBase
{
    private readonly IJobPilotFacade _facade;

    public NotificationsController(IJobPilotFacade facade) => _facade = facade;

    [HttpGet]
    public async Task<ActionResult<PagedResult<Notification>>> GetNotifications(
        [FromQuery] bool unreadOnly = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
        => FromFacadeResult(await _facade.Notifications.GetNotificationsAsync(CurrentUserId, unreadOnly, page, pageSize, cancellationToken));

    [HttpGet("unread-count")]
    public async Task<ActionResult<int>> GetUnreadCount(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Notifications.GetUnreadCountAsync(CurrentUserId, cancellationToken));

    [HttpPost("dispatch")]
    public async Task<ActionResult<bool>> Dispatch([FromBody] Notification notification, CancellationToken cancellationToken)
    {
        notification.Id = notification.Id == Guid.Empty ? Guid.CreateVersion7() : notification.Id;
        notification.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.Notifications.DispatchNotificationAsync(notification, cancellationToken));
    }

    [HttpPost("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Notifications.MarkAsReadAsync(CurrentUserId, id, cancellationToken));

    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Notifications.MarkAllAsReadAsync(CurrentUserId, cancellationToken));

    [HttpGet("channels")]
    public async Task<ActionResult<IReadOnlyList<NotificationChannel>>> GetChannels(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Notifications.GetChannelsAsync(CurrentUserId, cancellationToken));

    [HttpPut("channels")]
    public async Task<ActionResult<NotificationChannel>> SaveChannel([FromBody] NotificationChannel channel, CancellationToken cancellationToken)
    {
        channel.Id = channel.Id == Guid.Empty ? Guid.CreateVersion7() : channel.Id;
        channel.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.Notifications.SaveChannelAsync(channel, cancellationToken));
    }

    [HttpPost("channels/{channel}/verify")]
    public async Task<IActionResult> VerifyChannel(NotificationChannelType channel, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Notifications.VerifyChannelAsync(CurrentUserId, channel, cancellationToken));

    [HttpGet("preferences")]
    public async Task<ActionResult<IReadOnlyList<NotificationPreference>>> GetPreferences(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Notifications.GetPreferencesAsync(CurrentUserId, cancellationToken));

    [HttpPut("preferences")]
    public async Task<IActionResult> SavePreferences([FromBody] List<NotificationPreference> preferences, CancellationToken cancellationToken)
    {
        foreach (var p in preferences) p.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.Notifications.SavePreferencesAsync(CurrentUserId, preferences, cancellationToken));
    }
}
