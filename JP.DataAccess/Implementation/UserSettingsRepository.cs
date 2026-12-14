using JP.DataAccess.Interface;
using JP.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace JP.DataAccess.Implementation;

/// <summary>
/// EF Core 10 implementation for Module A (Identity &amp; Settings).
/// </summary>
public sealed class UserSettingsRepository : IUserSettingsRepository
{
    private readonly ApplicationDbContext _context;

    public UserSettingsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<AppUser?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.Users
            .Include(u => u.Settings)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public async Task<UserSettings?> GetSettingsAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.UserSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);

    public async Task UpsertSettingsAsync(UserSettings settings, CancellationToken cancellationToken = default)
    {
        var existing = await _context.UserSettings
            .FirstOrDefaultAsync(s => s.UserId == settings.UserId, cancellationToken);

        settings.UpdatedAt = DateTimeOffset.UtcNow;

        if (existing is null)
        {
            await _context.UserSettings.AddAsync(settings, cancellationToken);
            return;
        }

        existing.AutomationPaused = settings.AutomationPaused;
        existing.DefaultMode = settings.DefaultMode;
        existing.DailyEmailCap = settings.DailyEmailCap;
        existing.MinSendGapSeconds = settings.MinSendGapSeconds;
        existing.QuietHoursStart = settings.QuietHoursStart;
        existing.QuietHoursEnd = settings.QuietHoursEnd;
        existing.DigestFrequency = settings.DigestFrequency;
        existing.SnippetRetentionDays = settings.SnippetRetentionDays;
        existing.StoreFullBodies = settings.StoreFullBodies;
        existing.UpdatedAt = settings.UpdatedAt;
    }

    public async Task<bool> IsAutomationPausedAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var paused = await _context.UserSettings
            .AsNoTracking()
            .Where(s => s.UserId == userId)
            .Select(s => (bool?)s.AutomationPaused)
            .FirstOrDefaultAsync(cancellationToken);

        // Fail-safe: pause automation if settings record does not yet exist.
        return paused ?? true;
    }

    public async Task SetAutomationPausedAsync(Guid userId, bool isPaused, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        var updated = await _context.UserSettings
            .Where(s => s.UserId == userId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(s => s.AutomationPaused, isPaused)
                    .SetProperty(s => s.UpdatedAt, now),
                cancellationToken);

        if (updated == 0)
        {
            await _context.UserSettings.AddAsync(
                new UserSettings
                {
                    UserId = userId,
                    AutomationPaused = isPaused,
                    UpdatedAt = now
                },
                cancellationToken);
        }
    }

    public async Task UpdateLastLoginAsync(Guid userId, DateTimeOffset loginAt, CancellationToken cancellationToken = default)
    {
        await _context.Users
            .Where(u => u.Id == userId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(u => u.LastLoginAt, loginAt),
                cancellationToken);
    }

    public async Task SoftDeleteUserAsync(Guid userId, DateTimeOffset deletedAt, CancellationToken cancellationToken = default)
    {
        await _context.Users
            .Where(u => u.Id == userId && u.DeletedAt == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(u => u.DeletedAt, deletedAt),
                cancellationToken);
    }

    public async Task HardDeleteUserAndAnonymizeAuditAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = _context.Database.CurrentTransaction is null;
        await using var transaction = ownsTransaction
            ? await _context.Database.BeginTransactionAsync(cancellationToken)
            : null;

        await _context.AuditLogs
            .IgnoreQueryFilters()
            .Where(a => a.UserId == userId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(a => a.UserId, (Guid?)null),
                cancellationToken);

        await _context.Users
            .IgnoreQueryFilters()
            .Where(u => u.Id == userId)
            .ExecuteDeleteAsync(cancellationToken);

        if (transaction is not null)
        {
            await transaction.CommitAsync(cancellationToken);
        }
    }
}
