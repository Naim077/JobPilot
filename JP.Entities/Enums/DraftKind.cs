using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="DraftKind"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum DraftKind
{
    [EnumMember(Value = "email")]
    Email,
    [EnumMember(Value = "form_answers")]
    FormAnswers,
    [EnumMember(Value = "followup_email")]
    FollowupEmail,
}
