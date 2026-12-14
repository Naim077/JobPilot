using JP.DataAccess.Interface.Models;
using JP.Entities.Discovery;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using JP.Facade.Common;

namespace JP.Facade.Interface;

public interface IJobDiscoveryFacade
{
    Task<FacadeResult<Company>> ResolveOrCreateCompanyAsync(string name, string? domain = null, string? website = null, CancellationToken cancellationToken = default);

    Task<FacadeResult<IReadOnlyList<JobSource>>> GetEnabledSourcesAsync(Guid? userId = null, CancellationToken cancellationToken = default);
    Task<FacadeResult<JobSource>> CreateJobSourceAsync(JobSource source, CancellationToken cancellationToken = default);
    Task<FacadeResult> RecordSourceRunAsync(Guid sourceId, string status, string? error = null, CancellationToken cancellationToken = default);

    Task<FacadeResult<IReadOnlyList<SearchProfile>>> GetSearchProfilesAsync(Guid userId, bool activeOnly = false, CancellationToken cancellationToken = default);
    Task<FacadeResult<SearchProfile>> CreateSearchProfileAsync(SearchProfile profile, CancellationToken cancellationToken = default);
    Task<FacadeResult<SearchProfile>> UpdateSearchProfileAsync(SearchProfile profile, CancellationToken cancellationToken = default);
    Task<FacadeResult> DeleteSearchProfileAsync(Guid userId, Guid searchProfileId, CancellationToken cancellationToken = default);

    Task<FacadeResult<PagedResult<JobPosting>>> SearchPostingsAsync(Guid userId, JobPostingFilter filter, CancellationToken cancellationToken = default);
    Task<FacadeResult<JobPosting>> GetPostingAsync(Guid userId, Guid postingId, CancellationToken cancellationToken = default);
    Task<FacadeResult<JobPosting>> IntakePostingAsync(JobPosting posting, CancellationToken cancellationToken = default);
    Task<FacadeResult> ChangePostingStateAsync(Guid userId, Guid postingId, JobPostingState newState, CancellationToken cancellationToken = default);
    Task<FacadeResult> SaveMatchScoreAsync(Guid userId, Guid postingId, short matchScore, MatchExplanation explanation, CancellationToken cancellationToken = default);
    Task<FacadeResult<int>> ExpirePastDeadlinePostingsAsync(CancellationToken cancellationToken = default);

    Task<FacadeResult<IReadOnlyList<CompanyBlocklistEntry>>> GetBlockedCompaniesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult> BlockCompanyAsync(Guid userId, Guid companyId, string? reason = null, CancellationToken cancellationToken = default);
    Task<FacadeResult> UnblockCompanyAsync(Guid userId, Guid companyId, CancellationToken cancellationToken = default);
}
