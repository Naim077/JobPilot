using JP.DataAccess.Interface.Models;
using JP.Entities.Discovery;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using JP.Facade.Interface;
using JP.Web.UI.Infrastructure;
using JP.Web.UI.Models;
using JP.Web.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.UI.Controllers;

public sealed class JobDiscoveryController : AuthorizedControllerBase
{
    private readonly IJobPilotFacade _facade;

    public JobDiscoveryController(IJobPilotFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        JobPostingState? state,
        JobType? jobType,
        bool? isRemote,
        JobApplicationMethod? applicationMethod,
        short? minMatchScore,
        string? searchText,
        bool excludeBlockedCompanies = true,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var filter = new JobPostingFilter(
            state, jobType, isRemote, applicationMethod, minMatchScore, searchText, excludeBlockedCompanies, page, 20);

        var postingsRes = await _facade.JobDiscovery.SearchPostingsAsync(CurrentUserId, filter, cancellationToken);
        var profilesRes = await _facade.JobDiscovery.GetSearchProfilesAsync(CurrentUserId, cancellationToken: cancellationToken);
        var sourcesRes = await _facade.JobDiscovery.GetEnabledSourcesAsync(CurrentUserId, cancellationToken);
        var blockedRes = await _facade.JobDiscovery.GetBlockedCompaniesAsync(CurrentUserId, cancellationToken);

        var vm = new DiscoveryIndexViewModel
        {
            Postings = postingsRes.Value ?? new([], 0, page, 20),
            SearchProfiles = profilesRes.Value ?? [],
            Sources = sourcesRes.Value ?? [],
            BlockedCompanies = blockedRes.Value ?? [],
            State = state,
            JobType = jobType,
            IsRemote = isRemote,
            ApplicationMethod = applicationMethod,
            MinMatchScore = minMatchScore,
            SearchText = searchText,
            ExcludeBlockedCompanies = excludeBlockedCompanies
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IntakePosting(IntakePostingFormModel form, CancellationToken cancellationToken)
    {
        var companyRes = await _facade.JobDiscovery.ResolveOrCreateCompanyAsync(
            form.CompanyName, form.CompanyDomain, form.CompanyWebsite, cancellationToken);

        if (companyRes.IsFailure || companyRes.Value is null)
        {
            SetErrorToast(companyRes);
            return RedirectToAction(nameof(Index));
        }

        var posting = new JobPosting
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            CompanyId = companyRes.Value.Id,
            Title = form.Title,
            Location = form.Location,
            IsRemote = form.IsRemote,
            JobType = form.JobType,
            Description = form.Description,
            Url = form.Url,
            ApplicationMethod = form.ApplicationMethod,
            ApplicationEmail = form.ApplicationEmail,
            ApplicationUrl = form.ApplicationUrl,
            Deadline = form.Deadline,
            State = JobPostingState.New
        };

        var res = await _facade.JobDiscovery.IntakePostingAsync(posting, cancellationToken);
        if (res.IsSuccess) SetSuccessToast($"Added job posting '{posting.Title}'.");
        else SetErrorToast(res);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeState(Guid id, JobPostingState newState, CancellationToken cancellationToken)
    {
        var res = await _facade.JobDiscovery.ChangePostingStateAsync(CurrentUserId, id, newState, cancellationToken);
        if (res.IsSuccess) SetSuccessToast($"Posting marked as {UiFormatters.HumanizeEnum(newState)}.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSearchProfile(SearchProfileFormModel form, CancellationToken cancellationToken)
    {
        var entity = new SearchProfile
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            Name = form.Name,
            Keywords = UiFormatters.SplitCsv(form.KeywordsCsv),
            JobTypes = UiFormatters.SplitCsv(form.JobTypesCsv),
            Locations = UiFormatters.SplitCsv(form.LocationsCsv),
            RemoteOnly = form.RemoteOnly,
            MinExperienceYears = form.MinExperienceYears,
            MaxExperienceYears = form.MaxExperienceYears,
            IsActive = form.IsActive
        };

        var res = await _facade.JobDiscovery.CreateSearchProfileAsync(entity, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Search profile saved.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSearchProfile(Guid id, CancellationToken cancellationToken)
    {
        var res = await _facade.JobDiscovery.DeleteSearchProfileAsync(CurrentUserId, id, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Search profile deleted.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSource(JobSourceFormModel form, CancellationToken cancellationToken)
    {
        var config = form.Kind switch
        {
            JobSourceKind.Rss => new JobSourceConfig { FeedUrl = form.TargetUrl },
            JobSourceKind.Api => new JobSourceConfig { ApiEndpoint = form.TargetUrl },
            JobSourceKind.CareerPage => new JobSourceConfig { CareerPageUrl = form.TargetUrl },
            _ => new JobSourceConfig()
        };

        var source = new JobSource
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            Name = form.Name,
            Kind = form.Kind,
            Config = config,
            ScheduleCron = form.ScheduleCron,
            IsEnabled = form.IsEnabled
        };

        var res = await _facade.JobDiscovery.CreateJobSourceAsync(source, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Job source added.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BlockCompany(Guid companyId, string? reason, CancellationToken cancellationToken)
    {
        var res = await _facade.JobDiscovery.BlockCompanyAsync(CurrentUserId, companyId, reason, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Company added to blocklist.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UnblockCompany(Guid companyId, CancellationToken cancellationToken)
    {
        var res = await _facade.JobDiscovery.UnblockCompanyAsync(CurrentUserId, companyId, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Company removed from blocklist.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }
}
