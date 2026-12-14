using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="DeliveryStatus"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum DeliveryStatus
{
    [EnumMember(Value = "pending")]
    Pending,
    [EnumMember(Value = "sent")]
    Sent,
    [EnumMember(Value = "failed")]
    Failed,
    [EnumMember(Value = "suppressed")]
    Suppressed,
}
