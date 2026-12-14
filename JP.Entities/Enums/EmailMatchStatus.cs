using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="EmailMatchStatus"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum EmailMatchStatus
{
    [EnumMember(Value = "matched")]
    Matched,
    [EnumMember(Value = "ambiguous")]
    Ambiguous,
    [EnumMember(Value = "unmatched")]
    Unmatched,
    [EnumMember(Value = "ignored")]
    Ignored,
}
