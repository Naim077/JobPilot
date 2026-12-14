using System.Runtime.Serialization;

namespace JP.Entities.Enums;

/// <summary>Database enum <see cref="ImportJobKind"/> persisted as PostgreSQL text with a CHECK constraint.</summary>
public enum ImportJobKind
{
    [EnumMember(Value = "mailbox_history")]
    MailboxHistory,
}
