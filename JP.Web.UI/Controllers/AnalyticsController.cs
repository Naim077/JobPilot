using JP.Facade.Interface;
using JP.Web.UI.Infrastructure;
using JP.Web.UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.UI.Controllers;

public sealed class AnalyticsController : AuthorizedControllerBase
{
    private readonly IJobPilotFacade _facade;

    public AnalyticsController(IJobPilotFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var summaryRes = await _facade.Analytics.GetDashboardSummaryAsync(CurrentUserId, cancellationToken);
        var byCvRes = await _facade.Analytics.GetResponseRateByCvAsync(CurrentUserId, cancellationToken);
        var byMethodRes = await _facade.Analytics.GetResponseRateByMethodAsync(CurrentUserId, cancellationToken);
        var bySourceRes = await _facade.Analytics.GetResponseRateBySourceAsync(CurrentUserId, cancellationToken);
        var usageRes = await _facade.Operations.GetUsageHistoryAsync(CurrentUserId, CurrentLocalDay.AddDays(-30), CurrentLocalDay, cancellationToken);

        return View(new AnalyticsViewModel
        {
            Summary = summaryRes.Value ?? new(0, new Dictionary<JP.Entities.Enums.ApplicationStatus, int>(), 0, 0, 0, 0, 0),
            ByCv = byCvRes.Value ?? [],
            ByMethod = byMethodRes.Value ?? [],
            BySource = bySourceRes.Value ?? [],
            UsageHistory = usageRes.Value ?? []
        });
    }
}
