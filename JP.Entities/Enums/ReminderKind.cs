using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="ReminderKind"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum ReminderKind
{
    [EnumMember(Value = "followup")]
    Followup,
    [EnumMember(Value = "deadline")]
    Deadline,
    [EnumMember(Value = "interview_30m")]
    Interview30m,
    [EnumMember(Value = "interview_5m")]
    Interview5m,
    [EnumMember(Value = "custom")]
    Custom,
}
