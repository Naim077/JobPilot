using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="ConnectedAccountStatus"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum ConnectedAccountStatus
{
    [EnumMember(Value = "active")]
    Active,
    [EnumMember(Value = "revoked")]
    Revoked,
    [EnumMember(Value = "error")]
    Error,
}
