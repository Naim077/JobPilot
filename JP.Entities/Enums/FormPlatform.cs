using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="FormPlatform"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum FormPlatform
{
    [EnumMember(Value = "greenhouse")]
    Greenhouse,
    [EnumMember(Value = "lever")]
    Lever,
    [EnumMember(Value = "workable")]
    Workable,
    [EnumMember(Value = "custom")]
    Custom,
}
