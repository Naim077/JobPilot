using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Applications;
using JP.Entities.Email;
using JP.Entities.Identity;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Notifications;

/// <summary>
/// Deduplicated user alert/notification record (<c>notifications</c>).
/// </summary>
[Table("notifications")]
[Index(nameof(UserId), nameof(DedupeKey), IsUnique = true)]
[Index(nameof(UserId), nameof(CreatedAt), IsDescending = [false, true])]
public class Notification : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [Column("type", TypeName = "nvarchar(64)")]
    public NotificationType Type { get; set; }

    [Range(1, 3)]
    [Column("priority", TypeName = "smallint")]
    public short Priority { get; set; } = 2;

    [Column("application_id")]
    [ForeignKey(nameof(Application))]
    public Guid? ApplicationId { get; set; }

    [Column("message_id")]
    [ForeignKey(nameof(Message))]
    public Guid? MessageId { get; set; }

    [Column("interview_id")]
    [ForeignKey(nameof(Interview))]
    public Guid? InterviewId { get; set; }

    [Required]
    [MaxLength(300)]
    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Column("body", TypeName = "nvarchar(max)")]
    public string Body { get; set; } = string.Empty;

    [Column("payload", TypeName = "nvarchar(max)")]
    public NotificationPayload? Payload { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("dedupe_key")]
    public string DedupeKey { get; set; } = string.Empty;

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("read_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? ReadAt { get; set; }

    [InverseProperty(nameof(AppUser.Notifications))]
    public virtual AppUser User { get; set; } = null!;

    [InverseProperty(nameof(Application.Notifications))]
    public virtual Application? Application { get; set; }

    [InverseProperty(nameof(EmailMessage.Notifications))]
    public virtual EmailMessage? Message { get; set; }

    [InverseProperty(nameof(Interview.Notifications))]
    public virtual Interview? Interview { get; set; }

    [InverseProperty(nameof(NotificationDelivery.Notification))]
    public virtual ICollection<NotificationDelivery> Deliveries { get; set; } = new List<NotificationDelivery>();
}
