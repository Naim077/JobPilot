using JP.DataAccess.Interface;
using JP.DataAccess.Interface.Models;
using JP.Entities.Enums;
using JP.Entities.Notifications;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace JP.DataAccess.Implementation;

/// <summary>
/// EF Core 10 implementation for Module H (Notification Channels, Preferences, Deduplicated Alerts &amp; Deliveries).
/// </summary>
public sealed class NotificationRepository : INotificationRepository
{
    private readonly ApplicationDbContext _context;

    public NotificationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<NotificationChannel>> GetChannelsAsync(
        Guid userId,
        bool enabledOnly = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.NotificationChannels
            .AsNoTracking()
            .Where(c => c.UserId == userId);

        if (enabledOnly)
        {
            query = query.Where(c => c.IsEnabled);
        }

        return await query
            .OrderBy(c => c.Channel)
            .ToListAsync(cancellationToken);
    }

    public async Task<NotificationChannel?> GetChannelAsync(
        Guid userId,
        NotificationChannelType channel,
        CancellationToken cancellationToken = default)
        => await _context.NotificationChannels
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.UserId == userId && c.Channel == channel, cancellationToken);

    public async Task UpsertChannelAsync(NotificationChannel channel, CancellationToken cancellationToken = default)
    {
        var existing = await _context.NotificationChannels
            .FirstOrDefaultAsync(c => c.UserId == channel.UserId && c.Channel == channel.Channel, cancellationToken);

        if (existing is null)
        {
            await _context.NotificationChannels.AddAsync(channel, cancellationToken);
            return;
        }

        existing.EndpointEnc = channel.EndpointEnc;
        existing.IsEnabled = channel.IsEnabled;
        existing.VerifiedAt = channel.VerifiedAt;
    }

    public async Task MarkChannelVerifiedAsync(
        Guid userId,
        NotificationChannelType channel,
        DateTimeOffset verifiedAt,
        CancellationToken cancellationToken = default)
    {
        await _context.NotificationChannels
            .Where(c => c.UserId == userId && c.Channel == channel)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(c => c.VerifiedAt, verifiedAt),
                cancellationToken);
    }

    public async Task<IReadOnlyList<NotificationPreference>> GetPreferencesAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
        => await _context.NotificationPreferences
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .ToListAsync(cancellationToken);

    public async Task<NotificationDeliveryMode> GetDeliveryModeAsync(
        Guid userId,
        NotificationType type,
        NotificationChannelType channel,
        CancellationToken cancellationToken = default)
    {
        var mode = await _context.NotificationPreferences
            .AsNoTracking()
            .Where(p => p.UserId == userId && p.Type == type && p.Channel == channel)
            .Select(p => (NotificationDeliveryMode?)p.Mode)
            .FirstOrDefaultAsync(cancellationToken);

        return mode ?? NotificationDeliveryMode.Immediate;
    }

    public async Task UpsertPreferencesAsync(
        Guid userId,
        IEnumerable<NotificationPreference> preferences,
        CancellationToken cancellationToken = default)
    {
        var incoming = preferences.ToList();
        if (incoming.Count == 0)
        {
            return;
        }

        var existingList = await _context.NotificationPreferences
            .Where(p => p.UserId == userId)
            .ToListAsync(cancellationToken);

        var existingMap = existingList.ToDictionary(p => (p.Type, p.Channel));

        foreach (var pref in incoming)
        {
            pref.UserId = userId;
            if (existingMap.TryGetValue((pref.Type, pref.Channel), out var existing))
            {
                existing.Mode = pref.Mode;
            }
            else
            {
                await _context.NotificationPreferences.AddAsync(pref, cancellationToken);
            }
        }
    }

    public async Task<bool> ExistsByDedupeKeyAsync(Guid userId, string dedupeKey, CancellationToken cancellationToken = default)
        => await _context.Notifications
            .AnyAsync(n => n.UserId == userId && n.DedupeKey == dedupeKey, cancellationToken);

    public async Task<bool> TryCreateNotificationAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        if (await ExistsByDedupeKeyAsync(notification.UserId, notification.DedupeKey, cancellationToken))
        {
            return false;
        }

        await _context.Notifications.AddAsync(notification, cancellationToken);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            _context.Entry(notification).State = EntityState.Detached;
            return false;
        }
    }

    public async Task<PagedResult<Notification>> GetNotificationsAsync(
        Guid userId,
        bool unreadOnly = false,
        int page = 1,
        int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        var safePage = Math.Max(1, page);
        var safeSize = Math.Clamp(pageSize, 1, 200);

        var query = _context.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId);

        if (unreadOnly)
        {
            query = query.Where(n => n.ReadAt == null);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(n => n.CreatedAt)
            .Skip((safePage - 1) * safeSize)
            .Take(safeSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Notification>(items, totalCount, safePage, safeSize);
    }

    public async Task<int> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.Notifications
            .CountAsync(n => n.UserId == userId && n.ReadAt == null, cancellationToken);

    public async Task MarkAsReadAsync(Guid userId, Guid notificationId, DateTimeOffset readAt, CancellationToken cancellationToken = default)
    {
        await _context.Notifications
            .Where(n => n.UserId == userId && n.Id == notificationId && n.ReadAt == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(n => n.ReadAt, readAt),
                cancellationToken);
    }

    public async Task MarkAllAsReadAsync(Guid userId, DateTimeOffset readAt, CancellationToken cancellationToken = default)
    {
        await _context.Notifications
            .Where(n => n.UserId == userId && n.ReadAt == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(n => n.ReadAt, readAt),
                cancellationToken);
    }

    public async Task AddDeliveriesAsync(IEnumerable<NotificationDelivery> deliveries, CancellationToken cancellationToken = default)
        => await _context.NotificationDeliveries.AddRangeAsync(deliveries, cancellationToken);

    public async Task<IReadOnlyList<NotificationDelivery>> GetDueDeliveriesAsync(
        DateTimeOffset nowUtc,
        int batchSize = 100,
        CancellationToken cancellationToken = default)
    {
        var take = Math.Clamp(batchSize, 1, 500);
        return await _context.NotificationDeliveries
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(d => d.Notification)
            .Where(d => d.Status == DeliveryStatus.Pending
                        && (d.NextAttemptAt == null || d.NextAttemptAt <= nowUtc))
            .OrderBy(d => d.NextAttemptAt ?? DateTimeOffset.MinValue)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateDeliveryResultAsync(
        Guid deliveryId,
        DeliveryStatus status,
        int attempts,
        DateTimeOffset? nextAttemptAt = null,
        DateTimeOffset? sentAt = null,
        string? lastError = null,
        CancellationToken cancellationToken = default)
    {
        await _context.NotificationDeliveries
            .IgnoreQueryFilters()
            .Where(d => d.Id == deliveryId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(d => d.Status, status)
                    .SetProperty(d => d.Attempts, attempts)
                    .SetProperty(d => d.NextAttemptAt, nextAttemptAt)
                    .SetProperty(d => d.SentAt, sentAt)
                    .SetProperty(d => d.LastError, lastError),
                cancellationToken);
    }
}
