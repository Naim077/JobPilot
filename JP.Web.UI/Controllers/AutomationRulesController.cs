using JP.Entities.Automation;
using JP.Entities.Enums;
using JP.Facade.Interface;
using JP.Web.UI.Infrastructure;
using JP.Web.UI.Models;
using JP.Web.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.UI.Controllers;

public sealed class AutomationRulesController : AuthorizedControllerBase
{
    private readonly IJobPilotFacade _facade;

    public AutomationRulesController(IJobPilotFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var rulesRes = await _facade.AutomationRules.GetRulesAsync(CurrentUserId, cancellationToken: cancellationToken);
        var docsRes = await _facade.ProfileVault.GetDocumentsAsync(CurrentUserId, DocumentKind.Cv, cancellationToken);
        var pausedRes = await _facade.UserSettings.IsAutomationPausedAsync(CurrentUserId, cancellationToken);

        return View(new AutomationRulesIndexViewModel
        {
            Rules = rulesRes.Value ?? [],
            CvDocuments = docsRes.Value ?? [],
            IsAutomationPaused = pausedRes.IsSuccess && pausedRes.Value
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AutomationRuleFormModel form, CancellationToken cancellationToken)
    {
        var rule = new AutomationRule
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            Name = form.Name,
            IsActive = form.IsActive,
            Mode = form.Mode,
            MinMatchScore = form.MinMatchScore,
            AllowedMethods = UiFormatters.SplitCsv(form.AllowedMethodsCsv),
            DailyCap = form.DailyCap,
            DefaultCvDocumentId = form.DefaultCvDocumentId,
            TemplateKey = form.TemplateKey
        };

        var res = await _facade.AutomationRules.CreateRuleAsync(rule, cancellationToken);
        if (res.IsSuccess) SetSuccessToast($"Rule '{rule.Name}' created.");
        else SetErrorToast(res);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(Guid id, bool isActive, CancellationToken cancellationToken)
    {
        var res = await _facade.AutomationRules.SetRuleActiveAsync(CurrentUserId, id, isActive, cancellationToken);
        if (res.IsSuccess) SetSuccessToast(isActive ? "Rule enabled." : "Rule disabled.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var res = await _facade.AutomationRules.DeleteRuleAsync(CurrentUserId, id, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Automation rule deleted.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }
}
