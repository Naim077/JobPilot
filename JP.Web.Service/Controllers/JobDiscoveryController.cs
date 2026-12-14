using JP.DataAccess.Interface.Models;
using JP.Entities.Discovery;
using JP.Entities.Enums;
using JP.Facade.Interface;
using JP.Web.Service.Contracts;
using JP.Web.Service.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.Service.Controllers;

[Route("api/v1/discovery")]
public sealed class JobDiscoveryController : ApiControllerBase
{
    private readonly IJobPilotFacade _facade;

    public JobDiscoveryController(IJobPilotFacade facade) => _facade = facade;

    [HttpPost("companies/resolve")]
    public async Task<ActionResult<Company>> ResolveCompany([FromBody] ResolveCompanyRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.JobDiscovery.ResolveOrCreateCompanyAsync(req.Name, req.Domain, req.Website, cancellationToken));

    [HttpGet("sources")]
    public async Task<ActionResult<IReadOnlyList<JobSource>>> GetSources(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.JobDiscovery.GetEnabledSourcesAsync(CurrentUserId, cancellationToken));

    [HttpPost("sources")]
    public async Task<ActionResult<JobSource>> CreateSource([FromBody] JobSource source, CancellationToken cancellationToken)
    {
        source.Id = source.Id == Guid.Empty ? Guid.CreateVersion7() : source.Id;
        source.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.JobDiscovery.CreateJobSourceAsync(source, cancellationToken));
    }

    [HttpPost("sources/{sourceId:guid}/run-result")]
    public async Task<IActionResult> RecordSourceRun(Guid sourceId, [FromBody] RecordSourceRunRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.JobDiscovery.RecordSourceRunAsync(sourceId, req.Status, req.Error, cancellationToken));

    [HttpGet("search-profiles")]
    public async Task<ActionResult<IReadOnlyList<SearchProfile>>> GetSearchProfiles([FromQuery] bool activeOnly = false, CancellationToken cancellationToken = default)
        => FromFacadeResult(await _facade.JobDiscovery.GetSearchProfilesAsync(CurrentUserId, activeOnly, cancellationToken));

    [HttpPost("search-profiles")]
    public async Task<ActionResult<SearchProfile>> CreateSearchProfile([FromBody] SearchProfile profile, CancellationToken cancellationToken)
    {
        profile.Id = profile.Id == Guid.Empty ? Guid.CreateVersion7() : profile.Id;
        profile.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.JobDiscovery.CreateSearchProfileAsync(profile, cancellationToken));
    }

    [HttpPut("search-profiles/{id:guid}")]
    public async Task<ActionResult<SearchProfile>> UpdateSearchProfile(Guid id, [FromBody] SearchProfile profile, CancellationToken cancellationToken)
    {
        profile.Id = id;
        profile.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.JobDiscovery.UpdateSearchProfileAsync(profile, cancellationToken));
    }

    [HttpDelete("search-profiles/{id:guid}")]
    public async Task<IActionResult> DeleteSearchProfile(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.JobDiscovery.DeleteSearchProfileAsync(CurrentUserId, id, cancellationToken));

    [HttpGet("postings")]
    public async Task<ActionResult<PagedResult<JobPosting>>> SearchPostings(
        [FromQuery] JobPostingState? state,
        [FromQuery] JobType? jobType,
        [FromQuery] bool? isRemote,
        [FromQuery] JobApplicationMethod? applicationMethod,
        [FromQuery] short? minMatchScore,
        [FromQuery] string? searchText,
        [FromQuery] bool excludeBlockedCompanies = true,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        var filter = new JobPostingFilter(state, jobType, isRemote, applicationMethod, minMatchScore, searchText, excludeBlockedCompanies, page, pageSize);
        return FromFacadeResult(await _facade.JobDiscovery.SearchPostingsAsync(CurrentUserId, filter, cancellationToken));
    }

    [HttpGet("postings/{id:guid}")]
    public async Task<ActionResult<JobPosting>> GetPosting(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.JobDiscovery.GetPostingAsync(CurrentUserId, id, cancellationToken));

    [HttpPost("postings")]
    public async Task<ActionResult<JobPosting>> IntakePosting([FromBody] JobPosting posting, CancellationToken cancellationToken)
    {
        posting.Id = posting.Id == Guid.Empty ? Guid.CreateVersion7() : posting.Id;
        posting.UserId = CurrentUserId;
        return CreatedFromFacadeResult(await _facade.JobDiscovery.IntakePostingAsync(posting, cancellationToken), nameof(GetPosting), p => new { id = p.Id });
    }

    [HttpPut("postings/{id:guid}/state")]
    public async Task<IActionResult> ChangeState(Guid id, [FromBody] ChangePostingStateRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.JobDiscovery.ChangePostingStateAsync(CurrentUserId, id, req.NewState, cancellationToken));

    [HttpPut("postings/{id:guid}/match-score")]
    public async Task<IActionResult> SaveMatchScore(Guid id, [FromBody] SaveMatchScoreRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.JobDiscovery.SaveMatchScoreAsync(CurrentUserId, id, req.MatchScore, req.Explanation, cancellationToken));

    [HttpGet("blocklist")]
    public async Task<ActionResult<IReadOnlyList<CompanyBlocklistEntry>>> GetBlockedCompanies(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.JobDiscovery.GetBlockedCompaniesAsync(CurrentUserId, cancellationToken));

    [HttpPost("blocklist")]
    public async Task<IActionResult> BlockCompany([FromBody] BlockCompanyRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.JobDiscovery.BlockCompanyAsync(CurrentUserId, req.CompanyId, req.Reason, cancellationToken));

    [HttpDelete("blocklist/{companyId:guid}")]
    public async Task<IActionResult> UnblockCompany(Guid companyId, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.JobDiscovery.UnblockCompanyAsync(CurrentUserId, companyId, cancellationToken));
}
