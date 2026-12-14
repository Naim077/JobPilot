using JP.Entities.Enums;
using JP.Entities.Identity;
using JP.Facade.Interface;
using JP.Web.UI.Models;
using JP.Web.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.UI.Controllers;

public sealed class AccountController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly IJobPilotFacade _facade;
    private readonly HttpContextCurrentUser _currentUser;

    public AccountController(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        IJobPilotFacade facade,
        HttpContextCurrentUser currentUser)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _facade = facade;
        _currentUser = currentUser;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (user is null || user.DeletedAt.HasValue)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.IsLockedOut
                ? "Account is temporarily locked due to failed login attempts."
                : "Invalid email or password.");
            return View(model);
        }

        _currentUser.SetUserOverride(user.Id);
        await _facade.UserSettings.RecordLoginAsync(user.Id, HttpContext.Connection.RemoteIpAddress, cancellationToken);

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        return RedirectToAction("Index", "Dashboard");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard");

        return View(new RegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userId = Guid.CreateVersion7();
        var email = model.Email.Trim();

        var user = new AppUser
        {
            Id = userId,
            UserName = email,
            Email = email,
            DisplayName = model.DisplayName.Trim(),
            Timezone = string.IsNullOrWhiteSpace(model.Timezone) ? "UTC" : model.Timezone.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };

        var createResult = await _userManager.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            foreach (var err in createResult.Errors)
                ModelState.AddModelError(string.Empty, err.Description);
            return View(model);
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

        await _signInManager.SignInAsync(user, isPersistent: false);
        TempData["ToastSuccess"] = "Welcome to JobPilot! Complete your Profile Vault to get started.";
        return RedirectToAction("Index", "Dashboard");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied() => View();
}
