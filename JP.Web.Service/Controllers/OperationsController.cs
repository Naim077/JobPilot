using JP.DataAccess.Interface.Models;
using JP.Entities.Operations;
using JP.Facade.Interface;
using JP.Web.Service.Contracts;
using JP.Web.Service.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.Service.Controllers;

[Route("api/v1/operations")]
public sealed class OperationsController : ApiControllerBase
{
    private readonly IJobPilotFacade _facade;

    public OperationsController(IJobPilotFacade facade) => _facade = facade;

    [HttpGet("usage/daily")]
    public async Task<ActionResult<UsageCounter?>> GetDailyUsage([FromQuery] DateOnly? localDay, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Operations.GetDailyUsageAsync(CurrentUserId, localDay ?? CurrentLocalDay, cancellationToken));

    [HttpGet("usage/history")]
    public async Task<ActionResult<IReadOnlyList<UsageCounter>>> GetUsageHistory(
        [FromQuery] DateOnly? fromDay,
        [FromQuery] DateOnly? toDay,
        CancellationToken cancellationToken)
    {
        var end = toDay ?? CurrentLocalDay;
        var start = fromDay ?? end.AddDays(-30);
        return FromFacadeResult(await _facade.Operations.GetUsageHistoryAsync(CurrentUserId, start, end, cancellationToken));
    }

    [HttpPost("usage/llm-tokens")]
    public async Task<IActionResult> RecordLlmUsage([FromBody] RecordLlmUsageRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Operations.RecordLlmUsageAsync(CurrentUserId, req.LocalDay ?? CurrentLocalDay, req.Tokens, cancellationToken));

    [HttpPost("audit")]
    public async Task<IActionResult> RecordAudit([FromBody] RecordAuditRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Operations.RecordAuditAsync(CurrentUserId, req.Actor, req.Action, req.EntityType, req.EntityId, req.Payload, CurrentIpAddress, cancellationToken));

    [HttpGet("audit")]
    public async Task<ActionResult<PagedResult<AuditLog>>> QueryAuditLogs(
        [FromQuery] string? entityType,
        [FromQuery] string? entityId,
        [FromQuery] DateTimeOffset? fromUtc,
        [FromQuery] DateTimeOffset? toUtc,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
        => FromFacadeResult(await _facade.Operations.QueryAuditLogsAsync(CurrentUserId, entityType, entityId, fromUtc, toUtc, page, pageSize, cancellationToken));
}
