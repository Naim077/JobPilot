using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="ImportJobStatus"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum ImportJobStatus
{
    [EnumMember(Value = "queued")]
    Queued,
    [EnumMember(Value = "running")]
    Running,
    [EnumMember(Value = "done")]
    Done,
    [EnumMember(Value = "failed")]
    Failed,
}
