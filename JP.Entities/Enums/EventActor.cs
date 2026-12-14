using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="EventActor"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum EventActor
{
    [EnumMember(Value = "user")]
    User,
    [EnumMember(Value = "system")]
    System,
    [EnumMember(Value = "mail_monitor")]
    MailMonitor,
}
