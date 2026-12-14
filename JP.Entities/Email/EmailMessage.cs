using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Applications;
using JP.Entities.Identity;
using JP.Entities.Notifications;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Email;

/// <summary>
/// Ingested or sent email message (<c>email_messages</c>).
/// Content fields are append-only (subject to retention nulling); classification and match fields may be updated.
/// </summary>
[Table("email_messages")]
[Index(nameof(ConnectedAccountId), nameof(ProviderMessageId), IsUnique = true)]
[Index(nameof(UserId), nameof(ReceivedAt), IsDescending = [false, true])]
[Index(nameof(ThreadId), nameof(ReceivedAt))]
public class EmailMessage : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [Column("thread_id")]
    [ForeignKey(nameof(Thread))]
    public Guid ThreadId { get; set; }

    [Required]
    [Column("connected_account_id")]
    [ForeignKey(nameof(ConnectedAccount))]
    public Guid ConnectedAccountId { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("provider_message_id")]
    public string ProviderMessageId { get; set; } = string.Empty;

    [Required]
    [Column("direction", TypeName = "nvarchar(64)")]
    public MessageDirection Direction { get; set; }

    [Required]
    [MaxLength(320)]
    [Column("from_address")]
    public string FromAddress { get; set; } = string.Empty;

    [Column("to_addresses", TypeName = "nvarchar(max)")]
    public List<string> ToAddresses { get; set; } = [];

    [MaxLength(1000)]
    [Column("subject")]
    public string? Subject { get; set; }

    /// <summary>Short excerpt truncated to 300 characters; nulled after <c>snippet_retention_days</c>.</summary>
    [MaxLength(300)]
    [Column("snippet")]
    public string? Snippet { get; set; }

    [Column("received_at", TypeName = "datetimeoffset")]
    public DateTimeOffset ReceivedAt { get; set; }

    [Column("classification", TypeName = "nvarchar(64)")]
    public EmailClassification? Classification { get; set; }

    [Precision(4, 3)]
    [Column("classification_confidence", TypeName = "numeric(4,3)")]
    public decimal? ClassificationConfidence { get; set; }

    [Required]
    [Column("match_status", TypeName = "nvarchar(64)")]
    public EmailMatchStatus MatchStatus { get; set; } = EmailMatchStatus.Unmatched;

    [Precision(4, 3)]
    [Column("match_confidence", TypeName = "numeric(4,3)")]
    public decimal? MatchConfidence { get; set; }

    [Column("extracted", TypeName = "nvarchar(max)")]
    public ExtractedEmailEntities? Extracted { get; set; }

    /// <summary>Null unless user opts into <c>store_full_bodies</c>.</summary>
    [MaxLength(512)]
    [Column("body_storage_key")]
    public string? BodyStorageKey { get; set; }

    [Column("processed_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? ProcessedAt { get; set; }

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(AppUser.EmailMessages))]
    public virtual AppUser User { get; set; } = null!;

    [InverseProperty(nameof(EmailThread.Messages))]
    public virtual EmailThread Thread { get; set; } = null!;

    [InverseProperty(nameof(ConnectedAccount.EmailMessages))]
    public virtual ConnectedAccount ConnectedAccount { get; set; } = null!;

    [InverseProperty(nameof(EmailMatchCandidate.Message))]
    public virtual ICollection<EmailMatchCandidate> MatchCandidates { get; set; } = new List<EmailMatchCandidate>();

    [InverseProperty(nameof(Interview.SourceMessage))]
    public virtual ICollection<Interview> Interviews { get; set; } = new List<Interview>();

    [InverseProperty(nameof(Notification.Message))]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
