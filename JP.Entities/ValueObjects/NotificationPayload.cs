namespace JP.Entities.ValueObjects;

/// <summary>Typed JSONB structure for <c>notifications.payload</c>.</summary>
public sealed record NotificationPayload
{
    public string? CompanyName { get; init; }
    public string? RoleTitle { get; init; }
    public string? Summary { get; init; }
    public DateTimeOffset? Deadline { get; init; }
    public DateTimeOffset? ScheduledAt { get; init; }
    public string? DeepLink { get; init; }
    public Dictionary<string, string>? Metadata { get; init; }
}
