namespace JP.Entities.ValueObjects;

/// <summary>Typed JSONB structure for <c>job_postings.match_explanation</c>.</summary>
public sealed record MatchExplanation
{
    public List<string> MatchedSkills { get; init; } = [];
    public List<string> MissingSkills { get; init; } = [];
    public string? ExperienceSummary { get; init; }
    public string? LocationSummary { get; init; }
    public string? Rationale { get; init; }
}
