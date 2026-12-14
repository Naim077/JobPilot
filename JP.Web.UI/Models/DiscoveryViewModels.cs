using System.ComponentModel.DataAnnotations;
using JP.DataAccess.Interface.Models;
using JP.Entities.Discovery;
using JP.Entities.Enums;

namespace JP.Web.UI.Models;

public sealed class DiscoveryIndexViewModel
{
    public PagedResult<JobPosting> Postings { get; set; } = new([], 0, 1, 25);
    public IReadOnlyList<SearchProfile> SearchProfiles { get; set; } = [];
    public IReadOnlyList<JobSource> Sources { get; set; } = [];
    public IReadOnlyList<CompanyBlocklistEntry> BlockedCompanies { get; set; } = [];

    // Filter state
    public JobPostingState? State { get; set; }
    public JobType? JobType { get; set; }
    public bool? IsRemote { get; set; }
    public JobApplicationMethod? ApplicationMethod { get; set; }
    public short? MinMatchScore { get; set; }
    public string? SearchText { get; set; }
    public bool ExcludeBlockedCompanies { get; set; } = true;
}

public sealed class IntakePostingFormModel
{
    [Required, StringLength(250)]
    public string CompanyName { get; set; } = string.Empty;
    [StringLength(255)]
    public string? CompanyDomain { get; set; }
    [Url]
    public string? CompanyWebsite { get; set; }
    [Required, StringLength(300)]
    public string Title { get; set; } = string.Empty;
    [StringLength(200)]
    public string? Location { get; set; }
    public bool IsRemote { get; set; }
    public JobType JobType { get; set; } = JobType.Job;
    [Required]
    public string Description { get; set; } = string.Empty;
    [Url]
    public string? Url { get; set; }
    public JobApplicationMethod ApplicationMethod { get; set; } = JobApplicationMethod.Unknown;
    [EmailAddress]
    public string? ApplicationEmail { get; set; }
    [Url]
    public string? ApplicationUrl { get; set; }
    public DateOnly? Deadline { get; set; }
}

public sealed class SearchProfileFormModel
{
    public Guid? Id { get; set; }
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;
    public string? KeywordsCsv { get; set; }
    public string? JobTypesCsv { get; set; }
    public string? LocationsCsv { get; set; }
    public bool RemoteOnly { get; set; }
    public int? MinExperienceYears { get; set; }
    public int? MaxExperienceYears { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class JobSourceFormModel
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;
    public JobSourceKind Kind { get; set; } = JobSourceKind.Rss;
    [Url]
    public string? TargetUrl { get; set; }
    [StringLength(100)]
    public string? ScheduleCron { get; set; }
    public bool IsEnabled { get; set; } = true;
}
