namespace JP.Entities.ValueObjects;

/// <summary>Typed JSONB structure for <c>application_drafts.grounding</c> tracking profile facts used.</summary>
public sealed record DraftGrounding
{
    public List<string> ProfileFieldsUsed { get; init; } = [];
    public List<Guid> ExperienceIds { get; init; } = [];
    public List<Guid> ProjectIds { get; init; } = [];
    public List<string> SkillsReferenced { get; init; } = [];
    public List<string> AnswerBankKeysUsed { get; init; } = [];
}
