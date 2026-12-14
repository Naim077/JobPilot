using JP.DataAccess.Interface.Models;
using JP.Entities.Discovery;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;

namespace JP.DataAccess.Interface;

/// <summary>
/// Module C (Discovery): Manages companies, job sources, search profiles, job postings (dedupe + full-text search), and company blocklists.
/// </summary>
public interface IJobDiscoveryRepository
{
    // Global Companies
    Task<Company?> GetCompanyByIdAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<Company?> FindCompanyByNormalizedNameAsync(string normalizedName, CancellationToken cancellationToken = default);
    Task<Company?> FindCompanyByDomainAsync(string domain, CancellationToken cancellationToken = default);
    Task<Company> GetOrCreateCompanyAsync(Company company, CancellationToken cancellationToken = default);

    // Job Sources (platform-wide UserId == null + user-specific)
    Task<IReadOnlyList<JobSource>> GetEnabledSourcesAsync(Guid? userId = null, CancellationToken cancellationToken = default);
    Task<JobSource?> GetJobSourceByIdAsync(Guid sourceId, CancellationToken cancellationToken = default);
    Task AddJobSourceAsync(JobSource source, CancellationToken cancellationToken = default);
    void UpdateJobSource(JobSource source);
    Task UpdateSourceRunResultAsync(
        Guid sourceId,
        DateTimeOffset runAt,
        string status,
        string? error = null,
        CancellationToken cancellationToken = default);

    // Search Profiles
    Task<IReadOnlyList<SearchProfile>> GetSearchProfilesAsync(Guid userId, bool activeOnly = false, CancellationToken cancellationToken = default);
    Task<SearchProfile?> GetSearchProfileByIdAsync(Guid userId, Guid searchProfileId, CancellationToken cancellationToken = default);
    Task AddSearchProfileAsync(SearchProfile profile, CancellationToken cancellationToken = default);
    void UpdateSearchProfile(SearchProfile profile);
    void RemoveSearchProfile(SearchProfile profile);

    // Job Postings (intake, dedupe, full-text search via search_tsv, matching)
    Task<JobPosting?> GetPostingByIdAsync(Guid userId, Guid postingId, CancellationToken cancellationToken = default);
    Task<JobPosting?> FindPostingByDedupeHashAsync(Guid userId, string dedupeHash, CancellationToken cancellationToken = default);
    Task<bool> PostingExistsByDedupeHashAsync(Guid userId, string dedupeHash, CancellationToken cancellationToken = default);
    Task<PagedResult<JobPosting>> SearchPostingsAsync(Guid userId, JobPostingFilter filter, CancellationToken cancellationToken = default);
    Task AddPostingAsync(JobPosting posting, CancellationToken cancellationToken = default);
    Task UpdatePostingStateAsync(Guid userId, Guid postingId, JobPostingState newState, CancellationToken cancellationToken = default);
    Task UpdatePostingMatchScoreAsync(
        Guid userId,
        Guid postingId,
        short matchScore,
        MatchExplanation explanation,
        CancellationToken cancellationToken = default);
    Task<int> MarkExpiredPostingsAsync(DateOnly todayUtc, CancellationToken cancellationToken = default);

    // Company Blocklist
    Task<IReadOnlyList<CompanyBlocklistEntry>> GetBlockedCompaniesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> IsCompanyBlockedAsync(Guid userId, Guid companyId, CancellationToken cancellationToken = default);
    Task BlockCompanyAsync(CompanyBlocklistEntry entry, CancellationToken cancellationToken = default);
    Task UnblockCompanyAsync(Guid userId, Guid companyId, CancellationToken cancellationToken = default);
}
