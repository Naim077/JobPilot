using System.Net;
using JP.DataAccess.Interface;
using JP.Entities.Enums;
using JP.Entities.Identity;
using JP.Entities.ValueObjects;
using JP.Facade.Common;
using JP.Facade.Interface;

namespace JP.Facade.Implementation;

public sealed class UserSettingsFacade : IUserSettingsFacade
{
    private readonly IUnitOfWork _uow;

    public UserSettingsFacade(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<FacadeResult<AppUser>> GetUserWithSettingsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            return FacadeResult<AppUser>.Failure(FacadeErrorCode.ValidationFailed, "UserId is required.");

        var user = await _uow.UserSettings.GetUserByIdAsync(userId, cancellationToken);
        return user is null
            ? FacadeResult<AppUser>.Failure(FacadeErrorCode.NotFound, "User account was not found.")
            : FacadeResult<AppUser>.Success(user);
    }

    public async Task<FacadeResult<UserSettings>> GetSettingsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            return FacadeResult<UserSettings>.Failure(FacadeErrorCode.ValidationFailed, "UserId is required.");

        var settings = await _uow.UserSettings.GetSettingsAsync(userId, cancellationToken);
        return settings is null
            ? FacadeResult<UserSettings>.Failure(FacadeErrorCode.NotFound, "User settings were not found.")
            : FacadeResult<UserSettings>.Success(settings);
    }

    public async Task<FacadeResult<UserSettings>> SaveSettingsAsync(
        UserSettings settings,
        IPAddress? ip = null,
        CancellationToken cancellationToken = default)
    {
        var validator = new ValidationCollector()
            .NotEmpty(settings.UserId, nameof(settings.UserId))
            .Range(settings.DailyEmailCap, 1, 500, nameof(settings.DailyEmailCap))
            .Range(settings.MinSendGapSeconds, 30, 86_400, nameof(settings.MinSendGapSeconds))
            .Range(settings.SnippetRetentionDays, 1, 3650, nameof(settings.SnippetRetentionDays));

        if (settings.QuietHoursStart.HasValue != settings.QuietHoursEnd.HasValue)
            validator.AddError(nameof(settings.QuietHoursStart), "Both QuietHoursStart and QuietHoursEnd must be specified together.");

        if (validator.HasErrors)
            return validator.ToResult(settings);

        var user = await _uow.UserSettings.GetUserByIdAsync(settings.UserId, cancellationToken);
        if (user is null)
            return FacadeResult<UserSettings>.Failure(FacadeErrorCode.NotFound, "User account does not exist.");

        await _uow.UserSettings.UpsertSettingsAsync(settings, cancellationToken);
        await _uow.Operations.WriteAuditLogAsync(
            settings.UserId,
            AuditActor.User,
            "user_settings.updated",
            "user_settings",
            settings.UserId.ToString(),
            new AuditPayload
            {
                Summary = $"Updated settings (Mode={settings.DefaultMode}, Cap={settings.DailyEmailCap}, Paused={settings.AutomationPaused})"
            },
            ip,
            cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<UserSettings>.Success(settings);
    }

    public async Task<FacadeResult<bool>> IsAutomationPausedAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            return FacadeResult<bool>.Failure(FacadeErrorCode.ValidationFailed, "UserId is required.");

        var paused = await _uow.UserSettings.IsAutomationPausedAsync(userId, cancellationToken);
        return FacadeResult<bool>.Success(paused);
    }

    public async Task<FacadeResult> SetAutomationPausedAsync(
        Guid userId,
        bool isPaused,
        IPAddress? ip = null,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            return FacadeResult.Failure(FacadeErrorCode.ValidationFailed, "UserId is required.");

        await _uow.UserSettings.SetAutomationPausedAsync(userId, isPaused, cancellationToken);
        await _uow.Operations.WriteAuditLogAsync(
            userId,
            AuditActor.User,
            isPaused ? "automation.kill_switch_enabled" : "automation.kill_switch_disabled",
            "user_settings",
            userId.ToString(),
            new AuditPayload { Summary = isPaused ? "Global automation paused." : "Global automation resumed." },
            ip,
            cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> RecordLoginAsync(Guid userId, IPAddress? ip = null, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            return FacadeResult.Failure(FacadeErrorCode.ValidationFailed, "UserId is required.");

        await _uow.UserSettings.UpdateLastLoginAsync(userId, DateTimeOffset.UtcNow, cancellationToken);
        await _uow.Operations.WriteAuditLogAsync(
            userId,
            AuditActor.User,
            "auth.login",
            "app_users",
            userId.ToString(),
            ip: ip,
            cancellationToken: cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> SoftDeleteAccountAsync(Guid userId, IPAddress? ip = null, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            return FacadeResult.Failure(FacadeErrorCode.ValidationFailed, "UserId is required.");

        var now = DateTimeOffset.UtcNow;
        await _uow.UserSettings.SetAutomationPausedAsync(userId, true, cancellationToken);
        await _uow.UserSettings.SoftDeleteUserAsync(userId, now, cancellationToken);
        await _uow.Operations.WriteAuditLogAsync(
            userId,
            AuditActor.User,
            "account.soft_deleted",
            "app_users",
            userId.ToString(),
            ip: ip,
            cancellationToken: cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> PermanentlyDeleteAccountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            return FacadeResult.Failure(FacadeErrorCode.ValidationFailed, "UserId is required.");

        var user = await _uow.UserSettings.GetUserByIdAsync(userId, cancellationToken);
        if (user is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "User account was not found.");

        await _uow.UserSettings.HardDeleteUserAndAnonymizeAuditAsync(userId, cancellationToken);
        return FacadeResult.Success();
    }
}
