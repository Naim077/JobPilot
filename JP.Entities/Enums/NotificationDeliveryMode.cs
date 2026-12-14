using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="NotificationDeliveryMode"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum NotificationDeliveryMode
{
    [EnumMember(Value = "immediate")]
    Immediate,
    [EnumMember(Value = "digest")]
    Digest,
    [EnumMember(Value = "off")]
    Off,
}
