using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="AuditActor"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum AuditActor
{
    [EnumMember(Value = "user")]
    User,
    [EnumMember(Value = "system")]
    System,
    [EnumMember(Value = "admin")]
    Admin,
}
