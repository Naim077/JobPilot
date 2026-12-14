using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Email;
using JP.Entities.Identity;
using JP.Entities.Notifications;
using JP.Entities.Enums;

namespace JP.Entities.Applications;

/// <summary>
/// Scheduled or proposed interview/assessment session (<c>interviews</c>).
/// </summary>
[Table("interviews")]
public class Interview : IUserOwnedEntity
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
    [Column("kind", TypeName = "nvarchar(64)")]
    public InterviewKind Kind { get; set; }

    [Required]
    [Column("status", TypeName = "nvarchar(64)")]
    public InterviewStatus Status { get; set; } = InterviewStatus.Proposed;

    [Column("scheduled_at", TypeName = "datetimeoffset")]
    public DateTimeOffset ScheduledAt { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("timezone")]
    public string Timezone { get; set; } = "UTC";

    [Column("duration_minutes")]
    public int? DurationMinutes { get; set; }

    [MaxLength(2048)]
    [Column("join_url")]
    public string? JoinUrl { get; set; }

    [MaxLength(50)]
    [Column("phone_number")]
    public string? PhoneNumber { get; set; }

    [MaxLength(500)]
    [Column("location")]
    public string? Location { get; set; }

    [Column("source_message_id")]
    [ForeignKey(nameof(SourceMessage))]
    public Guid? SourceMessageId { get; set; }

    [MaxLength(255)]
    [Column("calendar_event_id")]
    public string? CalendarEventId { get; set; }

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(AppUser.Interviews))]
    public virtual AppUser User { get; set; } = null!;

    [InverseProperty(nameof(Application.Interviews))]
    public virtual Application Application { get; set; } = null!;

    [InverseProperty(nameof(EmailMessage.Interviews))]
    public virtual EmailMessage? SourceMessage { get; set; }

    [InverseProperty(nameof(Reminder.Interview))]
    public virtual ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

    [InverseProperty(nameof(Notification.Interview))]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
