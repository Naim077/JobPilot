using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;

namespace JP.Entities.Applications;

/// <summary>
/// Scheduled follow-up, deadline, or pre-interview reminder (<c>reminders</c>).
/// Polled via partial index on <c>(due_at)</c> where <c>state = 'pending'</c>.
/// </summary>
[Table("reminders")]
public class Reminder : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Column("application_id")]
    [ForeignKey(nameof(Application))]
    public Guid? ApplicationId { get; set; }

    [Column("interview_id")]
    [ForeignKey(nameof(Interview))]
    public Guid? InterviewId { get; set; }

    [Required]
    [Column("kind", TypeName = "nvarchar(64)")]
    public ReminderKind Kind { get; set; }

    [Column("due_at", TypeName = "datetimeoffset")]
    public DateTimeOffset DueAt { get; set; }

    [Required]
    [Column("state", TypeName = "nvarchar(64)")]
    public ReminderState State { get; set; } = ReminderState.Pending;

    [Column("payload", TypeName = "nvarchar(max)")]
    public ReminderPayload? Payload { get; set; }

    [Column("fired_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? FiredAt { get; set; }

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(AppUser.Reminders))]
    public virtual AppUser User { get; set; } = null!;

    [InverseProperty(nameof(Application.Reminders))]
    public virtual Application? Application { get; set; }

    [InverseProperty(nameof(Interview.Reminders))]
    public virtual Interview? Interview { get; set; }
}
