namespace JP.Entities.ValueObjects;

/// <summary>Typed JSONB structure for <c>form_templates.mapping</c>.</summary>
public sealed record FormTemplateMapping
{
    public Dictionary<string, string> FieldSelectors { get; init; } = [];
    public string? SubmitButtonSelector { get; init; }
    public string? NextStepButtonSelector { get; init; }
    public bool IsMultiPage { get; init; }
    public string? Notes { get; init; }
}
