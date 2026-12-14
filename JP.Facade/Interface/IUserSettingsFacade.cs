using System.Net;
using JP.Entities.Identity;
using JP.Facade.Common;

namespace JP.Facade.Interface;

public interface IUserSettingsFacade
{
    Task<FacadeResult<AppUser>> GetUserWithSettingsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<UserSettings>> GetSettingsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<UserSettings>> SaveSettingsAsync(UserSettings settings, IPAddress? ip = null, CancellationToken cancellationToken = default);
    Task<FacadeResult<bool>> IsAutomationPausedAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult> SetAutomationPausedAsync(Guid userId, bool isPaused, IPAddress? ip = null, CancellationToken cancellationToken = default);
    Task<FacadeResult> RecordLoginAsync(Guid userId, IPAddress? ip = null, CancellationToken cancellationToken = default);
    Task<FacadeResult> SoftDeleteAccountAsync(Guid userId, IPAddress? ip = null, CancellationToken cancellationToken = default);
    Task<FacadeResult> PermanentlyDeleteAccountAsync(Guid userId, CancellationToken cancellationToken = default);
}
