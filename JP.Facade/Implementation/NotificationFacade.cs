using JP.DataAccess.Interface;
using JP.DataAccess.Interface.Models;
using JP.Entities.Enums;
using JP.Entities.Notifications;
using JP.Facade.Common;
using JP.Facade.Interface;

namespace JP.Facade.Implementation;

public sealed class NotificationFacade : INotificationFacade
{
    private readonly IUnitOfWork _uow;

    public NotificationFacade(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<FacadeResult<IReadOnlyList<NotificationChannel>>> GetChannelsAsync(Guid userId, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<NotificationChannel>>.Success(await _uow.Notifications.GetChannelsAsync(userId, cancellationToken: cancellationToken));

    public async Task<FacadeResult<NotificationChannel>> SaveChannelAsync(NotificationChannel channel, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(channel.UserId, nameof(channel.UserId));

        if (channel.Channel != NotificationChannelType.InApp && (channel.EndpointEnc is null || channel.EndpointEnc.Length == 0))
            v.AddError(nameof(channel.EndpointEnc), $"Encrypted endpoint configuration is required for channel '{channel.Channel}'.");

        if (v.HasErrors)
            return v.ToResult(channel);

        await _uow.Notifications.UpsertChannelAsync(channel, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<NotificationChannel>.Success(channel);
    }

    public async Task<FacadeResult> VerifyChannelAsync(Guid userId, NotificationChannelType channel, CancellationToken cancellationToken = default)
    {
        var existing = await _uow.Notifications.GetChannelAsync(userId, channel, cancellationToken);
        if (existing is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Notification channel is not configured.");

        await _uow.Notifications.MarkChannelVerifiedAsync(userId, channel, DateTimeOffset.UtcNow, cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<IReadOnlyList<NotificationPreference>>> GetPreferencesAsync(Guid userId, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<NotificationPreference>>.Success(await _uow.Notifications.GetPreferencesAsync(userId, cancellationToken));

    public async Task<FacadeResult> SavePreferencesAsync(
        Guid userId,
        IEnumerable<NotificationPreference> preferences,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            return FacadeResult.Failure(FacadeErrorCode.ValidationFailed, "UserId is required.");

        await _uow.Notifications.UpsertPreferencesAsync(userId, preferences, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<bool>> DispatchNotificationAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(notification.UserId, nameof(notification.UserId))
            .Required(notification.Title, nameof(notification.Title), 300)
            .Required(notification.Body, nameof(notification.Body))
            .Required(notification.DedupeKey, nameof(notification.DedupeKey), 255)
            .Range(notification.Priority, (short)1, (short)3, nameof(notification.Priority));

        if (v.HasErrors)
            return v.ToResult(false);

        var created = await _uow.Notifications.TryCreateNotificationAsync(notification, cancellationToken);
        if (!created)
            return FacadeResult<bool>.Success(false);

        var enabledChannels = await _uow.Notifications.GetChannelsAsync(notification.UserId, enabledOnly: true, cancellationToken);
        var deliveries = new List<NotificationDelivery>();
        var now = DateTimeOffset.UtcNow;

        foreach (var ch in enabledChannels)
        {
            if (ch.Channel == NotificationChannelType.InApp)
                continue;

            var mode = await _uow.Notifications.GetDeliveryModeAsync(notification.UserId, notification.Type, ch.Channel, cancellationToken);

            var isUrgent = notification.Priority == 1 ||
                           notification.Type is NotificationType.InterviewInvite or NotificationType.Offer or NotificationType.CallReminder;

            if (mode == NotificationDeliveryMode.Off && !isUrgent)
                continue;

            deliveries.Add(new NotificationDelivery
            {
                NotificationId = notification.Id,
                Channel = ch.Channel,
                Status = DeliveryStatus.Pending,
                NextAttemptAt = (mode == NotificationDeliveryMode.Digest && !isUrgent) ? now.AddHours(12) : now
            });
        }

        if (deliveries.Count > 0)
        {
            await _uow.Notifications.AddDeliveriesAsync(deliveries, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);
        }

        return FacadeResult<bool>.Success(true);
    }

    public async Task<FacadeResult<PagedResult<Notification>>> GetNotificationsAsync(
        Guid userId,
        bool unreadOnly = false,
        int page = 1,
        int pageSize = 25,
        CancellationToken cancellationToken = default)
        => FacadeResult<PagedResult<Notification>>.Success(
            await _uow.Notifications.GetNotificationsAsync(userId, unreadOnly, page, pageSize, cancellationToken));

    public async Task<FacadeResult<int>> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default)
        => FacadeResult<int>.Success(await _uow.Notifications.GetUnreadCountAsync(userId, cancellationToken));

    public async Task<FacadeResult> MarkAsReadAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken = default)
    {
        await _uow.Notifications.MarkAsReadAsync(userId, notificationId, DateTimeOffset.UtcNow, cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await _uow.Notifications.MarkAllAsReadAsync(userId, DateTimeOffset.UtcNow, cancellationToken);
        return FacadeResult.Success();
    }
}
