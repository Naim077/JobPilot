using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using JP.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Email;

/// <summary>
/// Historical mailbox scan job discovering past job applications (<c>import_jobs</c>).
/// </summary>
[Table("import_jobs")]
[Index(nameof(UserId), nameof(CreatedAt), IsDescending = [false, true])]
public class ImportJob : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [Column("connected_account_id")]
    [ForeignKey(nameof(ConnectedAccount))]
    public Guid ConnectedAccountId { get; set; }

    [Required]
    [Column("kind", TypeName = "nvarchar(64)")]
    public ImportJobKind Kind { get; set; } = ImportJobKind.MailboxHistory;

    [Column("range_from", TypeName = "datetimeoffset")]
    public DateTimeOffset RangeFrom { get; set; }

    [Column("range_to", TypeName = "datetimeoffset")]
    public DateTimeOffset RangeTo { get; set; }

    [Required]
    [Column("status", TypeName = "nvarchar(64)")]
    public ImportJobStatus Status { get; set; } = ImportJobStatus.Queued;

    [Range(0, 100)]
    [Column("progress")]
    public int Progress { get; set; } = 0;

    [Column("found_count")]
    public int FoundCount { get; set; } = 0;

    [Column("error", TypeName = "nvarchar(max)")]
    public string? Error { get; set; }

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("finished_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? FinishedAt { get; set; }

    [InverseProperty(nameof(AppUser.ImportJobs))]
    public virtual AppUser User { get; set; } = null!;

    [InverseProperty(nameof(ConnectedAccount.ImportJobs))]
    public virtual ConnectedAccount ConnectedAccount { get; set; } = null!;
}
