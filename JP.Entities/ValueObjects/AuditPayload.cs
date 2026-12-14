namespace JP.Entities.ValueObjects;

/// <summary>Typed JSONB structure for <c>audit_log.payload</c>.</summary>
public sealed record AuditPayload
{
    public string? Summary { get; init; }
    public string? CorrelationId { get; init; }
    public Dictionary<string, string>? Changes { get; init; }
    public Dictionary<string, string>? Metadata { get; init; }
}
