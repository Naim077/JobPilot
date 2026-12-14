namespace JP.Entities.ValueObjects;

/// <summary>Typed JSONB structure for <c>job_postings.raw</c>.</summary>
public sealed record RawPostingPayload
{
    public string? SourceAdapter { get; init; }
    public string? ExternalId { get; init; }
    public string? RawPayloadJson { get; init; }
    public Dictionary<string, string>? Metadata { get; init; }
}
