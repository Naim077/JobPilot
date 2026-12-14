using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net;
using JP.Entities.Identity;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Operations;

/// <summary>
/// Append-only security and automated-action audit log (<c>audit_log</c>).
/// Uses <c>bigint</c> identity primary key. On account deletion, <c>user_id</c> is set to <c>NULL</c> (no cascade)
/// so security history survives without personal data.
/// </summary>
[Table("audit_log")]
[Index(nameof(UserId), nameof(CreatedAt), IsDescending = [false, true])]
[Index(nameof(EntityType), nameof(EntityId))]
[Comment("Append-only audit trail. Partition by month once it grows.")]
public class AuditLog
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id", TypeName = "bigint")]
    public long Id { get; set; }

    /// <summary>Nullable FK without cascade; set to <c>NULL</c> on account deletion to anonymize history.</summary>
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid? UserId { get; set; }

    [Required]
    [Column("actor", TypeName = "nvarchar(64)")]
    public AuditActor Actor { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("action")]
    public string Action { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("entity_type")]
    public string EntityType { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("entity_id")]
    public string EntityId { get; set; } = string.Empty;

    [Column("payload", TypeName = "nvarchar(max)")]
    public AuditPayload? Payload { get; set; }

    [Column("ip", TypeName = "nvarchar(45)")]
    public IPAddress? Ip { get; set; }

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(AppUser.AuditLogs))]
    public virtual AppUser? User { get; set; }
}
