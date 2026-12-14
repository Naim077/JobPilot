using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="ContactSource"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum ContactSource
{
    [EnumMember(Value = "posting")]
    Posting,
    [EnumMember(Value = "email")]
    Email,
    [EnumMember(Value = "manual")]
    Manual,
}
