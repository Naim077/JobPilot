namespace JP.Entities.ValueObjects;

/// <summary>Typed JSONB structure for <c>profiles.links</c>.</summary>
public sealed record ProfileLinks
{
    public string? Github { get; init; }
    public string? Linkedin { get; init; }
    public string? Portfolio { get; init; }
    public string? Website { get; init; }
    public Dictionary<string, string>? Additional { get; init; }
}
