using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using JP.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Email;

/// <summary>
/// User OAuth-connected mailbox account (<c>connected_accounts</c>).
/// OAuth tokens are stored encrypted (<c>bytea</c>) via ASP.NET Core Data Protection.
/// </summary>
[Table("connected_accounts")]
[Index(nameof(UserId), nameof(Provider), nameof(ProviderAccountId), IsUnique = true)]
public class ConnectedAccount : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [Column("provider", TypeName = "nvarchar(64)")]
    public EmailProvider Provider { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("provider_account_id")]
    public string ProviderAccountId { get; set; } = string.Empty;

    [Required]
    [MaxLength(320)]
    [Column("email_address")]
    public string EmailAddress { get; set; } = string.Empty;

    [Column("scopes", TypeName = "nvarchar(max)")]
    public List<string> Scopes { get; set; } = [];

    /// <summary>Application-encrypted OAuth access token (<c>bytea</c>).</summary>
    [Required]
    [Column("access_token_enc", TypeName = "varbinary(max)")]
    [Comment("Encrypted OAuth access token protected via ASP.NET Core Data Protection.")]
    public byte[] AccessTokenEnc { get; set; } = [];

    /// <summary>Application-encrypted OAuth refresh token (<c>bytea</c>).</summary>
    [Column("refresh_token_enc", TypeName = "varbinary(max)")]
    [Comment("Encrypted OAuth refresh token protected via ASP.NET Core Data Protection.")]
    public byte[]? RefreshTokenEnc { get; set; }

    [Column("token_expires_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? TokenExpiresAt { get; set; }

    [Required]
    [Column("status", TypeName = "nvarchar(64)")]
    public ConnectedAccountStatus Status { get; set; } = ConnectedAccountStatus.Active;

    /// <summary>Provider sync cursor (e.g., Gmail <c>historyId</c>) for idempotent incremental sync.</summary>
    [MaxLength(255)]
    [Column("sync_cursor")]
    public string? SyncCursor { get; set; }

    [Column("watch_expires_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? WatchExpiresAt { get; set; }

    [Column("last_sync_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? LastSyncAt { get; set; }

    [Column("last_error", TypeName = "nvarchar(max)")]
    public string? LastError { get; set; }

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(AppUser.ConnectedAccounts))]
    public virtual AppUser User { get; set; } = null!;

    [InverseProperty(nameof(EmailThread.ConnectedAccount))]
    public virtual ICollection<EmailThread> EmailThreads { get; set; } = new List<EmailThread>();

    [InverseProperty(nameof(EmailMessage.ConnectedAccount))]
    public virtual ICollection<EmailMessage> EmailMessages { get; set; } = new List<EmailMessage>();

    [InverseProperty(nameof(ImportJob.ConnectedAccount))]
    public virtual ICollection<ImportJob> ImportJobs { get; set; } = new List<ImportJob>();
}
