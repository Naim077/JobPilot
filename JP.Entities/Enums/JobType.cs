using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="JobType"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum JobType
{
    [EnumMember(Value = "job")]
    Job,
    [EnumMember(Value = "internship")]
    Internship,
    [EnumMember(Value = "contract")]
    Contract,
    [EnumMember(Value = "part_time")]
    PartTime,
}
