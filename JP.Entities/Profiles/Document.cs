using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using JP.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Profiles;

/// <summary>
/// Document vault metadata (<c>documents</c>). File bytes reside in encrypted object storage.
/// Supports soft deletion (<c>deleted_at</c>) and enforces one default active document per <c>(user_id, kind)</c>.
/// </summary>
[Table("documents")]
[Index(nameof(UserId), nameof(Kind))]
public class Document : IUserOwnedEntity, ISoftDeletable
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [Column("kind", TypeName = "nvarchar(64)")]
    public DocumentKind Kind { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("label")]
    public string Label { get; set; } = string.Empty;

    [Column("tags", TypeName = "nvarchar(max)")]
    public List<string> Tags { get; set; } = [];

    [Required]
    [MaxLength(255)]
    [Column("file_name")]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [Column("content_type")]
    public string ContentType { get; set; } = string.Empty;

    [Column("size_bytes", TypeName = "bigint")]
    public long SizeBytes { get; set; }

    [Required]
    [MaxLength(64)]
    [Column("sha256")]
    public string Sha256 { get; set; } = string.Empty;

    [Required]
    [MaxLength(512)]
    [Column("storage_key")]
    public string StorageKey { get; set; } = string.Empty;

    [Column("is_default")]
    public bool IsDefault { get; set; } = false;

    [Column("version")]
    public int Version { get; set; } = 1;

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("deleted_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? DeletedAt { get; set; }

    [InverseProperty(nameof(AppUser.Documents))]
    public virtual AppUser User { get; set; } = null!;
}
