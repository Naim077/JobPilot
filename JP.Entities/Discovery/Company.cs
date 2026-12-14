using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Applications;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Discovery;

/// <summary>
/// Shared global company directory (<c>companies</c>). Contains no personal user data.
/// </summary>
[Table("companies")]
[Index(nameof(NormalizedName), IsUnique = true)]
[Index(nameof(Domain))]
public class Company
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [MaxLength(250)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    [Column("normalized_name")]
    public string NormalizedName { get; set; } = string.Empty;

    [MaxLength(255)]
    [Column("domain")]
    public string? Domain { get; set; }

    [MaxLength(2048)]
    [Column("website")]
    public string? Website { get; set; }

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [InverseProperty(nameof(JobPosting.Company))]
    public virtual ICollection<JobPosting> JobPostings { get; set; } = new List<JobPosting>();

    [InverseProperty(nameof(Application.Company))]
    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    [InverseProperty(nameof(Contact.Company))]
    public virtual ICollection<Contact> Contacts { get; set; } = new List<Contact>();

    [InverseProperty(nameof(CompanyBlocklistEntry.Company))]
    public virtual ICollection<CompanyBlocklistEntry> BlockedByUsers { get; set; } = new List<CompanyBlocklistEntry>();
}
