using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Applications;

/// <summary>
/// Generated email or form-answer draft awaiting approval or dispatch (<c>application_drafts</c>).
/// Enforces at most one sent draft per <c>(application_id, kind)</c> and uses <c>xmin</c> optimistic concurrency.
/// </summary>
[Table("application_drafts")]
[Index(nameof(ApplicationId), nameof(Kind))]
[Index(nameof(UserId), nameof(Status))]
public class ApplicationDraft : IUserOwnedEntity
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
    public DraftKind Kind { get; set; }

    [Column("to_addresses", TypeName = "nvarchar(max)")]
    public List<string> ToAddresses { get; set; } = [];

    [MaxLength(500)]
    [Column("subject")]
    public string? Subject { get; set; }

    [Required]
    [Column("body", TypeName = "nvarchar(max)")]
    public string Body { get; set; } = string.Empty;

    [Column("attachment_document_ids", TypeName = "nvarchar(max)")]
    public List<Guid> AttachmentDocumentIds { get; set; } = [];

    [Required]
    [Column("status", TypeName = "nvarchar(64)")]
    public DraftStatus Status { get; set; } = DraftStatus.Draft;

    [MaxLength(100)]
    [Column("model")]
    public string? Model { get; set; }

    [MaxLength(50)]
    [Column("prompt_version")]
    public string? PromptVersion { get; set; }

    [Column("grounding", TypeName = "nvarchar(max)")]
    public DraftGrounding? Grounding { get; set; }

    [Column("flags", TypeName = "nvarchar(max)")]
    public DraftFlags? Flags { get; set; }

    [Column("approved_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? ApprovedAt { get; set; }

    [Column("sent_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? SentAt { get; set; }

    [MaxLength(255)]
    [Column("provider_message_id")]
    public string? ProviderMessageId { get; set; }

    [Column("error", TypeName = "nvarchar(max)")]
    public string? Error { get; set; }

    /// <summary>Optimistic concurrency token mapped to SQL Server <c>rowversion</c>.</summary>
    [Timestamp]
    [Column("row_version")]
    public byte[]? Version { get; set; }

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(AppUser.ApplicationDrafts))]
    public virtual AppUser User { get; set; } = null!;

    [InverseProperty(nameof(Application.Drafts))]
    public virtual Application Application { get; set; } = null!;
}
