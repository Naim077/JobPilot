using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="InterviewStatus"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum InterviewStatus
{
    [EnumMember(Value = "proposed")]
    Proposed,
    [EnumMember(Value = "confirmed")]
    Confirmed,
    [EnumMember(Value = "done")]
    Done,
    [EnumMember(Value = "cancelled")]
    Cancelled,
}
