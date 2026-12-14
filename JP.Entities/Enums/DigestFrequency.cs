using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="DigestFrequency"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum DigestFrequency
{
    [EnumMember(Value = "off")]
    Off,
    [EnumMember(Value = "daily")]
    Daily,
    [EnumMember(Value = "weekly")]
    Weekly,
}
