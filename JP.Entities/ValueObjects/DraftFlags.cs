namespace JP.Entities.ValueObjects;

/// <summary>Typed JSONB structure for <c>application_drafts.flags</c> highlighting unverified claims.</summary>
public sealed record DraftFlags
{
    public List<string> UnverifiedClaims { get; init; } = [];
    public List<string> Warnings { get; init; } = [];
    public bool RequiresManualReview { get; init; }
}
