using JP.Entities.Enums;
using JP.Entities.Identity;
using JP.Facade.Interface;
using JP.Web.Service.Contracts;
using JP.Web.Service.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.Service.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IJobPilotFacade _facade;
    private readonly JwtTokenService _jwt;
    private readonly ApiCurrentUser _currentUser;

    public AuthController(
        UserManager<AppUser> userManager,
        IJobPilotFacade facade,
        JwtTokenService jwt,
        ApiCurrentUser currentUser)
    {
        _userManager = userManager;
        _facade = facade;
        _jwt = jwt;
        _currentUser = currentUser;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<AuthTokenResponse>> Register([FromBody] RegisterRequest req, CancellationToken cancellationToken)
    {
        var email = req.Email.Trim();
        var user = new AppUser
        {
            Id = Guid.CreateVersion7(),
            UserName = email,
            Email = email,
            DisplayName = req.DisplayName.Trim(),
            Timezone = string.IsNullOrWhiteSpace(req.Timezone) ? "UTC" : req.Timezone.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };

        var created = await _userManager.CreateAsync(user, req.Password);
        if (!created.Succeeded)
        {
            return ValidationProblem(new ValidationProblemDetails(
                created.Errors.GroupBy(e => e.Code).ToDictionary(g => g.Key, g => g.Select(x => x.Description).ToArray())));
        }

        _currentUser.SetUserOverride(user.Id);
        await _facade.UserSettings.SaveSettingsAsync(
            new UserSettings
            {
                UserId = user.Id,
                AutomationPaused = false,
                DefaultMode = AutomationMode.Review,
                DailyEmailCap = 20,
                MinSendGapSeconds = 120,
                DigestFrequency = DigestFrequency.Daily,
                SnippetRetentionDays = 90,
                StoreFullBodies = false
            },
            HttpContext.Connection.RemoteIpAddress,
            cancellationToken);

        var (token, expires) = _jwt.IssueToken(user);
        return Created(string.Empty, new AuthTokenResponse(user.Id, user.Email!, user.DisplayName, token, expires));
    }

    [AllowAnonymous]
    [HttpPost("token")]
    public async Task<ActionResult<AuthTokenResponse>> Login([FromBody] LoginRequest req, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(req.Email.Trim());
        if (user is null || user.DeletedAt.HasValue || !await _userManager.CheckPasswordAsync(user, req.Password))
            return Unauthorized(new ProblemDetails { Status = 401, Title = "Invalid Credentials" });

        _currentUser.SetUserOverride(user.Id);
        await _facade.UserSettings.RecordLoginAsync(user.Id, HttpContext.Connection.RemoteIpAddress, cancellationToken);

        var (token, expires) = _jwt.IssueToken(user);
        return Ok(new AuthTokenResponse(user.Id, user.Email!, user.DisplayName, token, expires));
    }
}
