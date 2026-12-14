using JP.DataAccess.Interface;
using JP.Entities.Automation;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using JP.Facade.Common;
using JP.Facade.Interface;

namespace JP.Facade.Implementation;

public sealed class AutomationRuleFacade : IAutomationRuleFacade
{
    private static readonly HashSet<string> ValidMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "email", "web_form", "external_portal", "manual"
    };

    private readonly IUnitOfWork _uow;

    public AutomationRuleFacade(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<FacadeResult<IReadOnlyList<AutomationRule>>> GetRulesAsync(
        Guid userId,
        bool activeOnly = false,
        AutomationMode? mode = null,
        CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<AutomationRule>>.Success(
            await _uow.AutomationRules.GetRulesByUserAsync(userId, activeOnly, mode, cancellationToken));

    public async Task<FacadeResult<AutomationRule>> GetRuleAsync(Guid userId, Guid ruleId, CancellationToken cancellationToken = default)
    {
        var rule = await _uow.AutomationRules.GetRuleWithDocumentAsync(userId, ruleId, cancellationToken);
        return rule is null
            ? FacadeResult<AutomationRule>.Failure(FacadeErrorCode.NotFound, "Automation rule not found.")
            : FacadeResult<AutomationRule>.Success(rule);
    }

    public async Task<FacadeResult<AutomationRule>> CreateRuleAsync(AutomationRule rule, CancellationToken cancellationToken = default)
    {
        var v = await ValidateRuleAsync(rule, cancellationToken);
        if (v.HasErrors)
            return v.ToResult(rule);

        await _uow.AutomationRules.AddAsync(rule, cancellationToken);
        await _uow.Operations.WriteAuditLogAsync(
            rule.UserId,
            AuditActor.User,
            "automation_rule.created",
            "automation_rules",
            rule.Id.ToString(),
            new AuditPayload { Summary = $"Created rule '{rule.Name}' (Mode={rule.Mode})" },
            cancellationToken: cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<AutomationRule>.Success(rule);
    }

    public async Task<FacadeResult<AutomationRule>> UpdateRuleAsync(AutomationRule rule, CancellationToken cancellationToken = default)
    {
        var v = await ValidateRuleAsync(rule, cancellationToken);
        v.NotEmpty(rule.Id, nameof(rule.Id));
        if (v.HasErrors)
            return v.ToResult(rule);

        var existing = await _uow.AutomationRules.GetRuleWithDocumentAsync(rule.UserId, rule.Id, cancellationToken);
        if (existing is null)
            return FacadeResult<AutomationRule>.Failure(FacadeErrorCode.NotFound, "Automation rule not found.");

        rule.UpdatedAt = DateTimeOffset.UtcNow;
        _uow.AutomationRules.Update(rule);
        await _uow.Operations.WriteAuditLogAsync(
            rule.UserId,
            AuditActor.User,
            "automation_rule.updated",
            "automation_rules",
            rule.Id.ToString(),
            new AuditPayload { Summary = $"Updated rule '{rule.Name}' (Mode={rule.Mode}, Active={rule.IsActive})" },
            cancellationToken: cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<AutomationRule>.Success(rule);
    }

    public async Task<FacadeResult> SetRuleActiveAsync(Guid userId, Guid ruleId, bool isActive, CancellationToken cancellationToken = default)
    {
        var existing = await _uow.AutomationRules.GetRuleWithDocumentAsync(userId, ruleId, cancellationToken);
        if (existing is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Automation rule not found.");

        await _uow.AutomationRules.SetRuleActiveAsync(userId, ruleId, isActive, cancellationToken);
        await _uow.Operations.WriteAuditLogAsync(
            userId,
            AuditActor.User,
            isActive ? "automation_rule.enabled" : "automation_rule.disabled",
            "automation_rules",
            ruleId.ToString(),
            cancellationToken: cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> DeleteRuleAsync(Guid userId, Guid ruleId, CancellationToken cancellationToken = default)
    {
        var existing = await _uow.AutomationRules.GetByIdAsync(ruleId, cancellationToken);
        if (existing is null || existing.UserId != userId)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Automation rule not found.");

        _uow.AutomationRules.Remove(existing);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    private async Task<ValidationCollector> ValidateRuleAsync(AutomationRule rule, CancellationToken cancellationToken)
    {
        var v = new ValidationCollector()
            .NotEmpty(rule.UserId, nameof(rule.UserId))
            .Required(rule.Name, nameof(rule.Name), 150)
            .MaxLength(rule.TemplateKey, nameof(rule.TemplateKey), 100);

        if (rule.MinMatchScore.HasValue)
            v.Range(rule.MinMatchScore.Value, 0, 100, nameof(rule.MinMatchScore));

        if (rule.DailyCap is <= 0)
            v.AddError(nameof(rule.DailyCap), "DailyCap must be greater than 0 when specified.");

        if (rule.AllowedMethods.Count == 0)
            v.AddError(nameof(rule.AllowedMethods), "At least one AllowedMethod must be specified.");
        else if (rule.AllowedMethods.Any(m => !ValidMethods.Contains(m)))
            v.AddError(nameof(rule.AllowedMethods), "AllowedMethods contains an unsupported method.");

        if (rule.Mode == AutomationMode.Auto && (!rule.MinMatchScore.HasValue || rule.MinMatchScore.Value < 50))
            v.AddError(nameof(rule.MinMatchScore), "Auto-apply rules require a MinMatchScore of at least 50.");

        if (rule.DefaultCvDocumentId.HasValue)
        {
            var doc = await _uow.ProfileVault.GetDocumentByIdAsync(rule.UserId, rule.DefaultCvDocumentId.Value, cancellationToken);
            if (doc is null)
                v.AddError(nameof(rule.DefaultCvDocumentId), "Selected DefaultCvDocumentId does not exist in your vault.");
            else if (doc.Kind != DocumentKind.Cv)
                v.AddError(nameof(rule.DefaultCvDocumentId), "DefaultCvDocumentId must reference a document of kind CV.");
        }

        return v;
    }
}
