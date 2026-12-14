using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Discovery;

/// <summary>
/// Per-user excluded companies join entity (<c>company_blocklist</c>).
/// Composite primary key: <c>(user_id, company_id)</c>.
/// </summary>
[Table("company_blocklist")]
[PrimaryKey(nameof(UserId), nameof(CompanyId))]
public class CompanyBlocklistEntry : IUserOwnedEntity
{
    [Column("user_id")]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Column("company_id")]
    [ForeignKey(nameof(Company))]
    public Guid CompanyId { get; set; }

    [MaxLength(500)]
    [Column("reason")]
    public string? Reason { get; set; }

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(AppUser.BlockedCompanies))]
    public virtual AppUser User { get; set; } = null!;

    [InverseProperty(nameof(Company.BlockedByUsers))]
    public virtual Company Company { get; set; } = null!;
}
