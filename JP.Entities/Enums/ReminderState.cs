using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="ReminderState"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum ReminderState
{
    [EnumMember(Value = "pending")]
    Pending,
    [EnumMember(Value = "fired")]
    Fired,
    [EnumMember(Value = "cancelled")]
    Cancelled,
}
