using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="InterviewKind"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum InterviewKind
{
    [EnumMember(Value = "phone")]
    Phone,
    [EnumMember(Value = "video")]
    Video,
    [EnumMember(Value = "onsite")]
    Onsite,
    [EnumMember(Value = "assessment")]
    Assessment,
}
