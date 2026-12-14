using JP.DataAccess.Interface.Models;
using JP.Facade.Interface;
using JP.Web.Service.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.Service.Controllers;

[Route("api/v1/analytics")]
public sealed class AnalyticsController : ApiControllerBase
{
    private readonly IJobPilotFacade _facade;

    public AnalyticsController(IJobPilotFacade facade) => _facade = facade;

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardSummary>> GetDashboardSummary(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Analytics.GetDashboardSummaryAsync(CurrentUserId, cancellationToken));

    [HttpGet("response-rate/by-cv")]
    public async Task<ActionResult<IReadOnlyList<ResponseRateMetric>>> GetResponseRateByCv(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Analytics.GetResponseRateByCvAsync(CurrentUserId, cancellationToken));

    [HttpGet("response-rate/by-method")]
    public async Task<ActionResult<IReadOnlyList<ResponseRateMetric>>> GetResponseRateByMethod(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Analytics.GetResponseRateByMethodAsync(CurrentUserId, cancellationToken));

    [HttpGet("response-rate/by-source")]
    public async Task<ActionResult<IReadOnlyList<ResponseRateMetric>>> GetResponseRateBySource(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Analytics.GetResponseRateBySourceAsync(CurrentUserId, cancellationToken));

    [HttpGet("export")]
    public async Task<ActionResult<UserExportSnapshot>> ExportUserData(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Analytics.ExportUserDataAsync(CurrentUserId, cancellationToken));
}
