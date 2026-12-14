using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Discovery;

/// <summary>
/// User search preferences and matching criteria (<c>search_profiles</c>).
/// </summary>
[Table("search_profiles")]
[Index(nameof(UserId), nameof(IsActive))]
public class SearchProfile : IUserOwnedEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("keywords", TypeName = "nvarchar(max)")]
    public List<string> Keywords { get; set; } = [];

    [Column("job_types", TypeName = "nvarchar(max)")]
    public List<string> JobTypes { get; set; } = [];

    [Column("locations", TypeName = "nvarchar(max)")]
    public List<string> Locations { get; set; } = [];

    [Column("remote_only")]
    public bool RemoteOnly { get; set; } = false;

    [Column("min_experience_years")]
    public int? MinExperienceYears { get; set; }

    [Column("max_experience_years")]
    public int? MaxExperienceYears { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; } = true;

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(AppUser.SearchProfiles))]
    public virtual AppUser User { get; set; } = null!;
}
