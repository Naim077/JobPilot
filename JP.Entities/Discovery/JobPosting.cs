using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Applications;
using JP.Entities.Identity;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Discovery;

/// <summary>
/// Per-user discovered or manually added job posting (<c>job_postings</c>).
/// Includes SHA-256 deduplication hash and AI match score.
/// </summary>
[Table("job_postings")]
[Index(nameof(UserId), nameof(DedupeHash), IsUnique = true)]
[Index(nameof(UserId), nameof(State), nameof(MatchScore), IsDescending = [false, false, true])]
[Index(nameof(Deadline))]
public class JobPosting : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Column("source_id")]
    [ForeignKey(nameof(Source))]
    public Guid? SourceId { get; set; }

    [Required]
    [Column("company_id")]
    [ForeignKey(nameof(Company))]
    public Guid CompanyId { get; set; }

    [Required]
    [MaxLength(300)]
    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(200)]
    [Column("location")]
    public string? Location { get; set; }

    [Column("is_remote")]
    public bool IsRemote { get; set; } = false;

    [Required]
    [Column("job_type", TypeName = "nvarchar(64)")]
    public JobType JobType { get; set; } = JobType.Job;

    [Required]
    [Column("description", TypeName = "nvarchar(max)")]
    public string Description { get; set; } = string.Empty;

    [MaxLength(2048)]
    [Column("url")]
    public string? Url { get; set; }

    [Required]
    [Column("application_method", TypeName = "nvarchar(64)")]
    public JobApplicationMethod ApplicationMethod { get; set; } = JobApplicationMethod.Unknown;

    [MaxLength(320)]
    [Column("application_email", TypeName = "nvarchar(320)")]
    public string? ApplicationEmail { get; set; }

    [MaxLength(2048)]
    [Column("application_url")]
    public string? ApplicationUrl { get; set; }

    [Column("deadline", TypeName = "date")]
    public DateOnly? Deadline { get; set; }

    [Column("posted_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? PostedAt { get; set; }

    [Required]
    [Column("state", TypeName = "nvarchar(64)")]
    public JobPostingState State { get; set; } = JobPostingState.New;

    [Range(0, 100)]
    [Column("match_score", TypeName = "smallint")]
    public short? MatchScore { get; set; }

    [Column("match_explanation", TypeName = "nvarchar(max)")]
    public MatchExplanation? MatchExplanation { get; set; }

    /// <summary>SHA-256 of normalized company + title + canonical URL host and path (SRS FR-3.5).</summary>
    [Required]
    [MaxLength(64)]
    [Column("dedupe_hash")]
    public string DedupeHash { get; set; } = string.Empty;

    [Column("raw", TypeName = "nvarchar(max)")]
    public RawPostingPayload? Raw { get; set; }

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(AppUser.JobPostings))]
    public virtual AppUser User { get; set; } = null!;

    [InverseProperty(nameof(JobSource.JobPostings))]
    public virtual JobSource? Source { get; set; }

    [InverseProperty(nameof(Company.JobPostings))]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty(nameof(Application.Posting))]
    public virtual Application? Application { get; set; }
}
