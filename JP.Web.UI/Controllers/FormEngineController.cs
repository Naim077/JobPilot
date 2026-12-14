using JP.DataAccess.Interface.Models;
using JP.Entities.Enums;
using JP.Entities.Forms;
using JP.Facade.Interface;
using JP.Web.UI.Infrastructure;
using JP.Web.UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.UI.Controllers;

public sealed class FormEngineController : AuthorizedControllerBase
{
    private readonly IJobPilotFacade _facade;

    public FormEngineController(IJobPilotFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public async Task<IActionResult> Index(Guid? runId = null, CancellationToken cancellationToken = default)
    {
        var appsRes = await _facade.Applications.GetTrackerAsync(CurrentUserId, new ApplicationTrackerFilter(PageSize: 50), cancellationToken);
        FormRun? selected = null;
        if (runId.HasValue)
        {
            var runRes = await _facade.FormEngine.GetFormRunAsync(CurrentUserId, runId.Value, cancellationToken);
            if (runRes.IsSuccess) selected = runRes.Value;
        }

        return View(new FormEngineIndexViewModel
        {
            RecentApplications = appsRes.Value?.Items ?? [],
            SelectedRun = selected
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QueueRun(Guid applicationId, string url, CancellationToken cancellationToken)
    {
        var res = await _facade.FormEngine.QueueFormRunAsync(CurrentUserId, applicationId, url, CurrentLocalDay, cancellationToken: cancellationToken);
        if (res.IsSuccess && res.Value is not null)
        {
            SetSuccessToast("Automated form run queued.");
            return RedirectToAction(nameof(Index), new { runId = res.Value.Id });
        }

        SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveTemplate(string domain, FormPlatform platform, int version = 1, CancellationToken cancellationToken = default)
    {
        var template = new FormTemplate
        {
            Id = Guid.CreateVersion7(),
            Domain = domain,
            Platform = platform,
            Version = version,
            IsEnabled = true
        };

        var res = await _facade.FormEngine.SaveTemplateAsync(template, cancellationToken);
        if (res.IsSuccess) SetSuccessToast($"Form template for '{domain}' saved.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }
}
