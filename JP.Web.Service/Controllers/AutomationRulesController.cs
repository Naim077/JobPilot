using JP.Entities.Automation;
using JP.Entities.Enums;
using JP.Facade.Interface;
using JP.Web.Service.Contracts;
using JP.Web.Service.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.Service.Controllers;

[Route("api/v1/automation-rules")]
public sealed class AutomationRulesController : ApiControllerBase
{
    private readonly IJobPilotFacade _facade;

    public AutomationRulesController(IJobPilotFacade facade) => _facade = facade;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AutomationRule>>> GetRules(
        [FromQuery] bool activeOnly = false,
        [FromQuery] AutomationMode? mode = null,
        CancellationToken cancellationToken = default)
        => FromFacadeResult(await _facade.AutomationRules.GetRulesAsync(CurrentUserId, activeOnly, mode, cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AutomationRule>> GetRule(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.AutomationRules.GetRuleAsync(CurrentUserId, id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<AutomationRule>> CreateRule([FromBody] AutomationRule rule, CancellationToken cancellationToken)
    {
        rule.Id = rule.Id == Guid.Empty ? Guid.CreateVersion7() : rule.Id;
        rule.UserId = CurrentUserId;
        return CreatedFromFacadeResult(await _facade.AutomationRules.CreateRuleAsync(rule, cancellationToken), nameof(GetRule), r => new { id = r.Id });
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AutomationRule>> UpdateRule(Guid id, [FromBody] AutomationRule rule, CancellationToken cancellationToken)
    {
        rule.Id = id;
        rule.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.AutomationRules.UpdateRuleAsync(rule, cancellationToken));
    }

    [HttpPut("{id:guid}/active")]
    public async Task<IActionResult> SetRuleActive(Guid id, [FromBody] ToggleRuleActiveRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.AutomationRules.SetRuleActiveAsync(CurrentUserId, id, req.IsActive, cancellationToken));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteRule(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.AutomationRules.DeleteRuleAsync(CurrentUserId, id, cancellationToken));
}
