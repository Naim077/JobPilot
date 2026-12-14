namespace JP.Entities.ValueObjects;

/// <summary>Typed JSONB structure for <c>reminders.payload</c>.</summary>
public sealed record ReminderPayload
{
    public string? Title { get; init; }
    public string? Message { get; init; }
    public string? ActionUrl { get; init; }
    public Dictionary<string, string>? Metadata { get; init; }
}
