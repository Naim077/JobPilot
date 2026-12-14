namespace JP.Entities.ValueObjects;

/// <summary>Typed JSONB structure for <c>job_sources.config</c>.</summary>
public sealed record JobSourceConfig
{
    public string? FeedUrl { get; init; }
    public string? ApiEndpoint { get; init; }
    public string? CareerPageUrl { get; init; }
    public string? CssSelector { get; init; }
    public Dictionary<string, string>? QueryParams { get; init; }
    public Dictionary<string, string>? Headers { get; init; }
}
