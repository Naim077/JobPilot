using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="MessageDirection"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum MessageDirection
{
    [EnumMember(Value = "inbound")]
    Inbound,
    [EnumMember(Value = "outbound")]
    Outbound,
}
