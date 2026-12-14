using JP.Entities.Automation;
using JP.Entities.Enums;
using JP.Facade.Common;

namespace JP.Facade.Interface;

public interface IAutomationRuleFacade
{
    Task<FacadeResult<IReadOnlyList<AutomationRule>>> GetRulesAsync(Guid userId, bool activeOnly = false, AutomationMode? mode = null, CancellationToken cancellationToken = default);
    Task<FacadeResult<AutomationRule>> GetRuleAsync(Guid userId, Guid ruleId, CancellationToken cancellationToken = default);
    Task<FacadeResult<AutomationRule>> CreateRuleAsync(AutomationRule rule, CancellationToken cancellationToken = default);
    Task<FacadeResult<AutomationRule>> UpdateRuleAsync(AutomationRule rule, CancellationToken cancellationToken = default);
    Task<FacadeResult> SetRuleActiveAsync(Guid userId, Guid ruleId, bool isActive, CancellationToken cancellationToken = default);
    Task<FacadeResult> DeleteRuleAsync(Guid userId, Guid ruleId, CancellationToken cancellationToken = default);
}
