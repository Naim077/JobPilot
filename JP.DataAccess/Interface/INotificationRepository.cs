using JP.DataAccess.Interface.Models;
using JP.Entities.Enums;
using JP.Entities.Notifications;

namespace JP.DataAccess.Interface;

/// <summary>
/// Module H (Notifications): Manages delivery channels, user routing preferences, deduplicated alerts, and retryable delivery queues.
/// </summary>
public interface INotificationRepository
{
    // Channels (in_app, web_push, email, telegram, sms)
    Task<IReadOnlyList<NotificationChannel>> GetChannelsAsync(Guid userId, bool enabledOnly = false, CancellationToken cancellationToken = default);
    Task<NotificationChannel?> GetChannelAsync(Guid userId, NotificationChannelType channel, CancellationToken cancellationToken = default);
    Task UpsertChannelAsync(NotificationChannel channel, CancellationToken cancellationToken = default);
    Task MarkChannelVerifiedAsync(Guid userId, NotificationChannelType channel, DateTimeOffset verifiedAt, CancellationToken cancellationToken = default);

    // Preferences (type + channel -> immediate / digest / off)
    Task<IReadOnlyList<NotificationPreference>> GetPreferencesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<NotificationDeliveryMode> GetDeliveryModeAsync(
        Guid userId,
        NotificationType type,
        NotificationChannelType channel,
        CancellationToken cancellationToken = default);
    Task UpsertPreferencesAsync(Guid userId, IEnumerable<NotificationPreference> preferences, CancellationToken cancellationToken = default);

    // Notifications (deduplicated via UQ (user_id, dedupe_key))
    Task<bool> ExistsByDedupeKeyAsync(Guid userId, string dedupeKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Inserts the notification only if (user_id, dedupe_key) does not already exist. Returns false on duplicate.
    /// </summary>
    Task<bool> TryCreateNotificationAsync(Notification notification, CancellationToken cancellationToken = default);

    Task<PagedResult<Notification>> GetNotificationsAsync(
        Guid userId,
        bool unreadOnly = false,
        int page = 1,
        int pageSize = 25,
        CancellationToken cancellationToken = default);
    Task<int> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default);
    Task MarkAsReadAsync(Guid userId, Guid notificationId, DateTimeOffset readAt, CancellationToken cancellationToken = default);
    Task MarkAllAsReadAsync(Guid userId, DateTimeOffset readAt, CancellationToken cancellationToken = default);

    // Deliveries (worker dispatch & retry queue)
    Task AddDeliveriesAsync(IEnumerable<NotificationDelivery> deliveries, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<NotificationDelivery>> GetDueDeliveriesAsync(
        DateTimeOffset nowUtc,
        int batchSize = 100,
        CancellationToken cancellationToken = default);
    Task UpdateDeliveryResultAsync(
        Guid deliveryId,
        DeliveryStatus status,
        int attempts,
        DateTimeOffset? nextAttemptAt = null,
        DateTimeOffset? sentAt = null,
        string? lastError = null,
        CancellationToken cancellationToken = default);
}
