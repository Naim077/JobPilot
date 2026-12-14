using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Automation;
using JP.Entities.Discovery;
using JP.Entities.Email;
using JP.Entities.Forms;
using JP.Entities.Identity;
using JP.Entities.Notifications;
using JP.Entities.Profiles;
using JP.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Applications;

/// <summary>
/// Central job application tracker entity (<c>applications</c>).
/// Enforces single-application idempotency, soft deletion (<c>deleted_at</c>), and <c>xmin</c> optimistic concurrency.
/// </summary>
[Table("applications")]
[Index(nameof(IdempotencyKey), IsUnique = true)]
[Index(nameof(UserId), nameof(Status), nameof(LastActivityAt), IsDescending = [false, false, true])]
[Index(nameof(UserId), nameof(CompanyId))]
[Index(nameof(UserId), nameof(AppliedAt), IsDescending = [false, true])]
public class Application : IUserOwnedEntity, ISoftDeletable
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    /// <summary>Nullable because applications may be created manually or imported from mailbox history.</summary>
    [Column("posting_id")]
    [ForeignKey(nameof(Posting))]
    public Guid? PostingId { get; set; }

    [Required]
    [Column("company_id")]
    [ForeignKey(nameof(Company))]
    public Guid CompanyId { get; set; }

    [Required]
    [MaxLength(300)]
    [Column("role_title")]
    public string RoleTitle { get; set; } = string.Empty;

    [Required]
    [Column("method", TypeName = "nvarchar(64)")]
    public ApplicationSubmissionMethod Method { get; set; }

    [Required]
    [Column("status", TypeName = "nvarchar(64)")]
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Draft;

    [Required]
    [Column("source", TypeName = "nvarchar(64)")]
    public ApplicationSource Source { get; set; } = ApplicationSource.System;

    [Required]
    [Column("mode_used", TypeName = "nvarchar(64)")]
    public ApplicationModeUsed ModeUsed { get; set; } = ApplicationModeUsed.Review;

    [Column("rule_id")]
    [ForeignKey(nameof(Rule))]
    public Guid? RuleId { get; set; }

    [Column("cv_document_id")]
    [ForeignKey(nameof(CvDocument))]
    public Guid? CvDocumentId { get; set; }

    [Column("contact_id")]
    [ForeignKey(nameof(Contact))]
    public Guid? ContactId { get; set; }

    [Column("applied_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? AppliedAt { get; set; }

    [Column("last_activity_at", TypeName = "datetimeoffset")]
    public DateTimeOffset LastActivityAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>Hash of (user_id, company_id, normalized role_title, method) preventing duplicate submissions.</summary>
    [Required]
    [MaxLength(64)]
    [Column("idempotency_key")]
    public string IdempotencyKey { get; set; } = string.Empty;

    [Column("notes", TypeName = "nvarchar(max)")]
    public string? Notes { get; set; }

    /// <summary>Optimistic concurrency token mapped to SQL Server <c>rowversion</c>.</summary>
    [Timestamp]
    [Column("row_version")]
    public byte[]? Version { get; set; }

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("updated_at", TypeName = "datetimeoffset")]
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("deleted_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? DeletedAt { get; set; }

    // Parent / Lookup Navigations
    [InverseProperty(nameof(AppUser.Applications))]
    public virtual AppUser User { get; set; } = null!;

    [InverseProperty(nameof(JobPosting.Application))]
    public virtual JobPosting? Posting { get; set; }

    [InverseProperty(nameof(Company.Applications))]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty(nameof(AutomationRule.Applications))]
    public virtual AutomationRule? Rule { get; set; }

    public virtual Document? CvDocument { get; set; }

    public virtual Contact? Contact { get; set; }

    // Child Collections
    [InverseProperty(nameof(ApplicationDraft.Application))]
    public virtual ICollection<ApplicationDraft> Drafts { get; set; } = new List<ApplicationDraft>();

    [InverseProperty(nameof(ApplicationEvent.Application))]
    public virtual ICollection<ApplicationEvent> Events { get; set; } = new List<ApplicationEvent>();

    [InverseProperty(nameof(Interview.Application))]
    public virtual ICollection<Interview> Interviews { get; set; } = new List<Interview>();

    [InverseProperty(nameof(Reminder.Application))]
    public virtual ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

    [InverseProperty(nameof(FormRun.Application))]
    public virtual ICollection<FormRun> FormRuns { get; set; } = new List<FormRun>();

    [InverseProperty(nameof(EmailThread.Application))]
    public virtual ICollection<EmailThread> EmailThreads { get; set; } = new List<EmailThread>();

    [InverseProperty(nameof(EmailMatchCandidate.Application))]
    public virtual ICollection<EmailMatchCandidate> EmailMatchCandidates { get; set; } = new List<EmailMatchCandidate>();

    [InverseProperty(nameof(Notification.Application))]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
