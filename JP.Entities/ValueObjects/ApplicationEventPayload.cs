namespace JP.Entities.ValueObjects;

/// <summary>Typed JSONB structure for <c>application_events.payload</c>.</summary>
public sealed record ApplicationEventPayload
{
    public string? Note { get; init; }
    public Guid? DraftId { get; init; }
    public Guid? MessageId { get; init; }
    public Guid? FormRunId { get; init; }
    public Guid? InterviewId { get; init; }
    public string? Reason { get; init; }
    public Dictionary<string, string>? Metadata { get; init; }
}
