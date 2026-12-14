using JP.Entities.Identity;
using JP.Facade.Interface;
using JP.Web.Service.Contracts;
using JP.Web.Service.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.Service.Controllers;

[Route("api/v1/user-settings")]
public sealed class UserSettingsController : ApiControllerBase
{
    private readonly IJobPilotFacade _facade;

    public UserSettingsController(IJobPilotFacade facade) => _facade = facade;

    [HttpGet("me")]
    public async Task<ActionResult<AppUser>> GetMe(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.UserSettings.GetUserWithSettingsAsync(CurrentUserId, cancellationToken));

    [HttpGet]
    public async Task<ActionResult<UserSettings>> GetSettings(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.UserSettings.GetSettingsAsync(CurrentUserId, cancellationToken));

    [HttpPut]
    public async Task<ActionResult<UserSettings>> SaveSettings([FromBody] UserSettings settings, CancellationToken cancellationToken)
    {
        settings.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.UserSettings.SaveSettingsAsync(settings, CurrentIpAddress, cancellationToken));
    }

    [HttpGet("automation-paused")]
    public async Task<ActionResult<bool>> IsAutomationPaused(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.UserSettings.IsAutomationPausedAsync(CurrentUserId, cancellationToken));

    [HttpPut("automation-paused")]
    public async Task<IActionResult> SetAutomationPaused([FromBody] SetAutomationPausedRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.UserSettings.SetAutomationPausedAsync(CurrentUserId, req.IsPaused, CurrentIpAddress, cancellationToken));

    [HttpDelete("account")]
    public async Task<IActionResult> SoftDeleteAccount(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.UserSettings.SoftDeleteAccountAsync(CurrentUserId, CurrentIpAddress, cancellationToken));

    [HttpDelete("account/permanent")]
    public async Task<IActionResult> PermanentlyDeleteAccount(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.UserSettings.PermanentlyDeleteAccountAsync(CurrentUserId, cancellationToken));
}
