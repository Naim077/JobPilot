namespace JP.Entities.ValueObjects;

/// <summary>Typed JSONB item for <c>form_run_steps.fields</c>.</summary>
public sealed record FormFieldMapping
{
    public string Label { get; init; } = string.Empty;
    public string Selector { get; init; } = string.Empty;
    public string? MappedFrom { get; init; }
    public decimal Confidence { get; init; }
    public string? Value { get; init; }
}
