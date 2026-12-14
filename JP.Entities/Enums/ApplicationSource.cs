using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="ApplicationSource"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum ApplicationSource
{
    [EnumMember(Value = "system")]
    System,
    [EnumMember(Value = "manual")]
    Manual,
    [EnumMember(Value = "mailbox_import")]
    MailboxImport,
}
