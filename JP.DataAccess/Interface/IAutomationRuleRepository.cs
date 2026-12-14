using JP.Entities.Automation;
using JP.Entities.Enums;

namespace JP.DataAccess.Interface;

/// <summary>
/// Module D (Automation): Manages user-defined Review and Auto-Apply rules (FR-10.2).
/// </summary>
public interface IAutomationRuleRepository : IRepository<AutomationRule>
{
    Task<IReadOnlyList<AutomationRule>> GetRulesByUserAsync(
        Guid userId,
        bool activeOnly = false,
        AutomationMode? mode = null,
        CancellationToken cancellationToken = default);

    Task<AutomationRule?> GetRuleWithDocumentAsync(
        Guid userId,
        Guid ruleId,
        CancellationToken cancellationToken = default);

    Task SetRuleActiveAsync(
        Guid userId,
        Guid ruleId,
        bool isActive,
        CancellationToken cancellationToken = default);
}
