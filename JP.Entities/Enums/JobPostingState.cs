using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="JobPostingState"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum JobPostingState
{
    [EnumMember(Value = "new")]
    New,
    [EnumMember(Value = "saved")]
    Saved,
    [EnumMember(Value = "dismissed")]
    Dismissed,
    [EnumMember(Value = "applied")]
    Applied,
    [EnumMember(Value = "expired")]
    Expired,
}
