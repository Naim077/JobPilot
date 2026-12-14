using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Applications;

/// <summary>
/// Append-only audit timeline of status transitions and actions on an application (<c>application_events</c>).
/// </summary>
[Table("application_events")]
[Index(nameof(ApplicationId), nameof(OccurredAt))]
[Comment("Append-only table recording application timeline events and status transitions.")]
public class ApplicationEvent : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [Column("application_id")]
    [ForeignKey(nameof(Application))]
    public Guid ApplicationId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("type")]
    public string Type { get; set; } = string.Empty;

    [Required]
    [Column("actor", TypeName = "nvarchar(64)")]
    public EventActor Actor { get; set; }

    [Column("from_status", TypeName = "nvarchar(64)")]
    public ApplicationStatus? FromStatus { get; set; }

    [Column("to_status", TypeName = "nvarchar(64)")]
    public ApplicationStatus? ToStatus { get; set; }

    [Column("payload", TypeName = "nvarchar(max)")]
    public ApplicationEventPayload? Payload { get; set; }

    [Column("occurred_at", TypeName = "datetimeoffset")]
    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(AppUser.ApplicationEvents))]
    public virtual AppUser User { get; set; } = null!;

    [InverseProperty(nameof(Application.Events))]
    public virtual Application Application { get; set; } = null!;
}
