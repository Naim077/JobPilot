using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Identity;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Discovery;

/// <summary>
/// Job ingestion source adapter (<c>job_sources</c>).
/// When <see cref="UserId"/> is <c>null</c>, the source is platform-wide.
/// </summary>
[Table("job_sources")]
[Index(nameof(IsEnabled), nameof(LastRunAt))]
public class JobSource
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Nullable owner FK; <c>null</c> indicates a shared platform-wide source.</summary>
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid? UserId { get; set; }

    [Required]
    [Column("kind", TypeName = "nvarchar(64)")]
    public JobSourceKind Kind { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("config", TypeName = "nvarchar(max)")]
    public JobSourceConfig Config { get; set; } = new();

    [MaxLength(100)]
    [Column("schedule_cron")]
    public string? ScheduleCron { get; set; }

    [Column("is_enabled")]
    public bool IsEnabled { get; set; } = true;

    [Column("last_run_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? LastRunAt { get; set; }

    [MaxLength(50)]
    [Column("last_status")]
    public string? LastStatus { get; set; }

    [Column("last_error", TypeName = "nvarchar(max)")]
    public string? LastError { get; set; }

    [InverseProperty(nameof(AppUser.JobSources))]
    public virtual AppUser? User { get; set; }

    [InverseProperty(nameof(JobPosting.Source))]
    public virtual ICollection<JobPosting> JobPostings { get; set; } = new List<JobPosting>();
}
