using JP.DataAccess.Interface;
using JP.Entities.Automation;
using JP.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace JP.DataAccess.Implementation;

/// <summary>
/// EF Core 10 implementation for Module D (Automation Rules).
/// </summary>
public sealed class AutomationRuleRepository : Repository<AutomationRule>, IAutomationRuleRepository
{
    public AutomationRuleRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<IReadOnlyList<AutomationRule>> GetRulesByUserAsync(
        Guid userId,
        bool activeOnly = false,
        AutomationMode? mode = null,
        CancellationToken cancellationToken = default)
    {
        var query = Context.AutomationRules
            .AsNoTracking()
            .Include(r => r.DefaultCvDocument)
            .Where(r => r.UserId == userId);

        if (activeOnly)
        {
            query = query.Where(r => r.IsActive);
        }

        if (mode.HasValue)
        {
            query = query.Where(r => r.Mode == mode.Value);
        }

        return await query
            .OrderByDescending(r => r.UpdatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<AutomationRule?> GetRuleWithDocumentAsync(
        Guid userId,
        Guid ruleId,
        CancellationToken cancellationToken = default)
        => await Context.AutomationRules
            .AsNoTracking()
            .Include(r => r.DefaultCvDocument)
            .FirstOrDefaultAsync(r => r.UserId == userId && r.Id == ruleId, cancellationToken);

    public async Task SetRuleActiveAsync(
        Guid userId,
        Guid ruleId,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        await Context.AutomationRules
            .Where(r => r.UserId == userId && r.Id == ruleId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(r => r.IsActive, isActive)
                    .SetProperty(r => r.UpdatedAt, now),
                cancellationToken);
    }
}
