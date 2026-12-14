using JP.Entities.Identity;

namespace JP.DataAccess.Interface;

/// <summary>
/// Module A (Identity & Settings): Manages app_users lifecycle, user_settings, and global kill switch (FR-1.4, FR-10.1).
/// </summary>
public interface IUserSettingsRepository
{
    Task<AppUser?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<UserSettings?> GetSettingsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task UpsertSettingsAsync(UserSettings settings, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fast read executed by background workers before every email send or web-form submission (FR-10.1).
    /// </summary>
    Task<bool> IsAutomationPausedAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Toggles the global kill switch immediately via ExecuteUpdateAsync.
    /// </summary>
    Task SetAutomationPausedAsync(Guid userId, bool isPaused, CancellationToken cancellationToken = default);

    Task UpdateLastLoginAsync(Guid userId, DateTimeOffset loginAt, CancellationToken cancellationToken = default);
    Task SoftDeleteUserAsync(Guid userId, DateTimeOffset deletedAt, CancellationToken cancellationToken = default);

    /// <summary>
    /// Permanently removes the user (cascading all owned rows) while anonymizing audit_logs.user_id to NULL (FR-1.4).
    /// </summary>
    Task HardDeleteUserAndAnonymizeAuditAsync(Guid userId, CancellationToken cancellationToken = default);
}
