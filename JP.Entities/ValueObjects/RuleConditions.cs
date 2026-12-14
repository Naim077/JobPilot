namespace JP.Entities.ValueObjects;

/// <summary>Typed JSONB structure for <c>automation_rules.conditions</c>.</summary>
public sealed record RuleConditions
{
    public List<string> Keywords { get; init; } = [];
    public List<string> ExcludedKeywords { get; init; } = [];
    public List<string> JobTypes { get; init; } = [];
    public List<string> Locations { get; init; } = [];
    public bool? RemoteOnly { get; init; }
}
