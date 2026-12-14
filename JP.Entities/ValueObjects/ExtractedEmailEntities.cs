namespace JP.Entities.ValueObjects;

/// <summary>Typed JSONB structure for <c>email_messages.extracted</c>.</summary>
public sealed record ExtractedEmailEntities
{
    public List<DateTimeOffset> Dates { get; init; } = [];
    public List<string> Links { get; init; } = [];
    public List<string> PhoneNumbers { get; init; } = [];
    public List<DateTimeOffset> Deadlines { get; init; } = [];
    public string? MeetingUrl { get; init; }
    public string? ContactName { get; init; }
}
