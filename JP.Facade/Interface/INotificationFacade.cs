using JP.DataAccess.Interface.Models;
using JP.Entities.Enums;
using JP.Entities.Notifications;
using JP.Facade.Common;

namespace JP.Facade.Interface;

public interface INotificationFacade
{
    Task<FacadeResult<IReadOnlyList<NotificationChannel>>> GetChannelsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<NotificationChannel>> SaveChannelAsync(NotificationChannel channel, CancellationToken cancellationToken = default);
    Task<FacadeResult> VerifyChannelAsync(Guid userId, NotificationChannelType channel, CancellationToken cancellationToken = default);

    Task<FacadeResult<IReadOnlyList<NotificationPreference>>> GetPreferencesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult> SavePreferencesAsync(Guid userId, IEnumerable<NotificationPreference> preferences, CancellationToken cancellationToken = default);

    Task<FacadeResult<bool>> DispatchNotificationAsync(Notification notification, CancellationToken cancellationToken = default);
    Task<FacadeResult<PagedResult<Notification>>> GetNotificationsAsync(Guid userId, bool unreadOnly = false, int page = 1, int pageSize = 25, CancellationToken cancellationToken = default);
    Task<FacadeResult<int>> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult> MarkAsReadAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken = default);
    Task<FacadeResult> MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default);
}
