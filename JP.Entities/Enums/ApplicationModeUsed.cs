using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="ApplicationModeUsed"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum ApplicationModeUsed
{
    [EnumMember(Value = "review")]
    Review,
    [EnumMember(Value = "auto")]
    Auto,
    [EnumMember(Value = "manual")]
    Manual,
}
