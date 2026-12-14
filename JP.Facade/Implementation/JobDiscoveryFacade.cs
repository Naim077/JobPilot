using System.Security.Cryptography;
using System.Text;
using JP.DataAccess.Interface;
using JP.DataAccess.Interface.Models;
using JP.Entities.Discovery;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using JP.Facade.Common;
using JP.Facade.Interface;

namespace JP.Facade.Implementation;

public sealed class JobDiscoveryFacade : IJobDiscoveryFacade
{
    private readonly IUnitOfWork _uow;

    public JobDiscoveryFacade(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<FacadeResult<Company>> ResolveOrCreateCompanyAsync(
        string name,
        string? domain = null,
        string? website = null,
        CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .Required(name, nameof(name), 250)
            .MaxLength(domain, nameof(domain), 255)
            .ValidHttpUrl(website, nameof(website));

        if (v.HasErrors)
            return v.ToResult<Company>(null!);

        var normalized = NormalizeCompanyName(name);
        var company = await _uow.JobDiscovery.GetOrCreateCompanyAsync(
            new Company
            {
                Name = name.Trim(),
                NormalizedName = normalized,
                Domain = string.IsNullOrWhiteSpace(domain) ? null : domain.Trim().ToLowerInvariant(),
                Website = string.IsNullOrWhiteSpace(website) ? null : website.Trim()
            },
            cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<Company>.Success(company);
    }

    public async Task<FacadeResult<IReadOnlyList<JobSource>>> GetEnabledSourcesAsync(Guid? userId = null, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<JobSource>>.Success(await _uow.JobDiscovery.GetEnabledSourcesAsync(userId, cancellationToken));

    public async Task<FacadeResult<JobSource>> CreateJobSourceAsync(JobSource source, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .Required(source.Name, nameof(source.Name), 200)
            .MaxLength(source.ScheduleCron, nameof(source.ScheduleCron), 100);

        switch (source.Kind)
        {
            case JobSourceKind.Rss:
                v.ValidHttpUrl(source.Config.FeedUrl, "Config.FeedUrl", required: true);
                break;
            case JobSourceKind.Api:
                v.ValidHttpUrl(source.Config.ApiEndpoint, "Config.ApiEndpoint", required: true);
                break;
            case JobSourceKind.CareerPage:
                v.ValidHttpUrl(source.Config.CareerPageUrl, "Config.CareerPageUrl", required: true);
                break;
        }

        if (v.HasErrors)
            return v.ToResult(source);

        await _uow.JobDiscovery.AddJobSourceAsync(source, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<JobSource>.Success(source);
    }

    public async Task<FacadeResult> RecordSourceRunAsync(Guid sourceId, string status, string? error = null, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(sourceId, nameof(sourceId))
            .Required(status, nameof(status), 50);

        if (v.HasErrors)
            return v.ToResult();

        await _uow.JobDiscovery.UpdateSourceRunResultAsync(sourceId, DateTimeOffset.UtcNow, status.Trim(), error, cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<IReadOnlyList<SearchProfile>>> GetSearchProfilesAsync(Guid userId, bool activeOnly = false, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<SearchProfile>>.Success(await _uow.JobDiscovery.GetSearchProfilesAsync(userId, activeOnly, cancellationToken));

    public async Task<FacadeResult<SearchProfile>> CreateSearchProfileAsync(SearchProfile profile, CancellationToken cancellationToken = default)
    {
        var v = ValidateSearchProfile(profile);
        if (v.HasErrors)
            return v.ToResult(profile);

        await _uow.JobDiscovery.AddSearchProfileAsync(profile, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<SearchProfile>.Success(profile);
    }

    public async Task<FacadeResult<SearchProfile>> UpdateSearchProfileAsync(SearchProfile profile, CancellationToken cancellationToken = default)
    {
        var v = ValidateSearchProfile(profile).NotEmpty(profile.Id, nameof(profile.Id));
        if (v.HasErrors)
            return v.ToResult(profile);

        var existing = await _uow.JobDiscovery.GetSearchProfileByIdAsync(profile.UserId, profile.Id, cancellationToken);
        if (existing is null)
            return FacadeResult<SearchProfile>.Failure(FacadeErrorCode.NotFound, "Search profile not found.");

        _uow.JobDiscovery.UpdateSearchProfile(profile);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<SearchProfile>.Success(profile);
    }

    public async Task<FacadeResult> DeleteSearchProfileAsync(Guid userId, Guid searchProfileId, CancellationToken cancellationToken = default)
    {
        var existing = await _uow.JobDiscovery.GetSearchProfileByIdAsync(userId, searchProfileId, cancellationToken);
        if (existing is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Search profile not found.");

        _uow.JobDiscovery.RemoveSearchProfile(existing);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<PagedResult<JobPosting>>> SearchPostingsAsync(Guid userId, JobPostingFilter filter, CancellationToken cancellationToken = default)
        => FacadeResult<PagedResult<JobPosting>>.Success(await _uow.JobDiscovery.SearchPostingsAsync(userId, filter, cancellationToken));

    public async Task<FacadeResult<JobPosting>> GetPostingAsync(Guid userId, Guid postingId, CancellationToken cancellationToken = default)
    {
        var posting = await _uow.JobDiscovery.GetPostingByIdAsync(userId, postingId, cancellationToken);
        return posting is null
            ? FacadeResult<JobPosting>.Failure(FacadeErrorCode.NotFound, "Job posting not found.")
            : FacadeResult<JobPosting>.Success(posting);
    }

    public async Task<FacadeResult<JobPosting>> IntakePostingAsync(JobPosting posting, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(posting.UserId, nameof(posting.UserId))
            .NotEmpty(posting.CompanyId, nameof(posting.CompanyId))
            .Required(posting.Title, nameof(posting.Title), 300)
            .Required(posting.Description, nameof(posting.Description))
            .MaxLength(posting.Location, nameof(posting.Location), 200)
            .ValidHttpUrl(posting.Url, nameof(posting.Url))
            .ValidEmail(posting.ApplicationEmail, nameof(posting.ApplicationEmail))
            .ValidHttpUrl(posting.ApplicationUrl, nameof(posting.ApplicationUrl));

        if (posting.MatchScore.HasValue)
            v.Range(posting.MatchScore.Value, 0, 100, nameof(posting.MatchScore));

        if (v.HasErrors)
            return v.ToResult(posting);

        var company = await _uow.JobDiscovery.GetCompanyByIdAsync(posting.CompanyId, cancellationToken);
        if (company is null)
            return FacadeResult<JobPosting>.Failure(FacadeErrorCode.NotFound, "Referenced company does not exist.");

        if (await _uow.JobDiscovery.IsCompanyBlockedAsync(posting.UserId, posting.CompanyId, cancellationToken))
            return FacadeResult<JobPosting>.Failure(FacadeErrorCode.CompanyBlocked, $"Company '{company.Name}' is on your blocklist.");

        if (string.IsNullOrWhiteSpace(posting.DedupeHash))
            posting.DedupeHash = ComputePostingDedupeHash(company.NormalizedName, posting.Title, posting.Url);

        if (await _uow.JobDiscovery.PostingExistsByDedupeHashAsync(posting.UserId, posting.DedupeHash, cancellationToken))
            return FacadeResult<JobPosting>.Failure(FacadeErrorCode.Duplicate, "A duplicate job posting already exists in your inbox.");

        await _uow.JobDiscovery.AddPostingAsync(posting, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<JobPosting>.Success(posting);
    }

    public async Task<FacadeResult> ChangePostingStateAsync(Guid userId, Guid postingId, JobPostingState newState, CancellationToken cancellationToken = default)
    {
        var existing = await _uow.JobDiscovery.GetPostingByIdAsync(userId, postingId, cancellationToken);
        if (existing is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Job posting not found.");

        await _uow.JobDiscovery.UpdatePostingStateAsync(userId, postingId, newState, cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> SaveMatchScoreAsync(
        Guid userId,
        Guid postingId,
        short matchScore,
        MatchExplanation explanation,
        CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(userId, nameof(userId))
            .NotEmpty(postingId, nameof(postingId))
            .Range(matchScore, 0, 100, nameof(matchScore));

        if (v.HasErrors)
            return v.ToResult();

        var existing = await _uow.JobDiscovery.GetPostingByIdAsync(userId, postingId, cancellationToken);
        if (existing is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Job posting not found.");

        await _uow.JobDiscovery.UpdatePostingMatchScoreAsync(userId, postingId, matchScore, explanation, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<int>> ExpirePastDeadlinePostingsAsync(CancellationToken cancellationToken = default)
    {
        var todayUtc = DateOnly.FromDateTime(DateTime.UtcNow);
        var count = await _uow.JobDiscovery.MarkExpiredPostingsAsync(todayUtc, cancellationToken);
        return FacadeResult<int>.Success(count);
    }

    public async Task<FacadeResult<IReadOnlyList<CompanyBlocklistEntry>>> GetBlockedCompaniesAsync(Guid userId, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<CompanyBlocklistEntry>>.Success(await _uow.JobDiscovery.GetBlockedCompaniesAsync(userId, cancellationToken));

    public async Task<FacadeResult> BlockCompanyAsync(Guid userId, Guid companyId, string? reason = null, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(userId, nameof(userId))
            .NotEmpty(companyId, nameof(companyId))
            .MaxLength(reason, nameof(reason), 500);

        if (v.HasErrors)
            return v.ToResult();

        var company = await _uow.JobDiscovery.GetCompanyByIdAsync(companyId, cancellationToken);
        if (company is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Company was not found.");

        await _uow.JobDiscovery.BlockCompanyAsync(
            new CompanyBlocklistEntry
            {
                UserId = userId,
                CompanyId = companyId,
                Reason = reason?.Trim(),
                CreatedAt = DateTimeOffset.UtcNow
            },
            cancellationToken);

        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> UnblockCompanyAsync(Guid userId, Guid companyId, CancellationToken cancellationToken = default)
    {
        await _uow.JobDiscovery.UnblockCompanyAsync(userId, companyId, cancellationToken);
        return FacadeResult.Success();
    }

    private static ValidationCollector ValidateSearchProfile(SearchProfile profile)
    {
        var v = new ValidationCollector()
            .NotEmpty(profile.UserId, nameof(profile.UserId))
            .Required(profile.Name, nameof(profile.Name), 150);

        if (profile.MinExperienceYears is < 0)
            v.AddError(nameof(profile.MinExperienceYears), "MinExperienceYears cannot be negative.");

        if (profile.MaxExperienceYears is < 0)
            v.AddError(nameof(profile.MaxExperienceYears), "MaxExperienceYears cannot be negative.");

        if (profile.MinExperienceYears.HasValue && profile.MaxExperienceYears.HasValue &&
            profile.MaxExperienceYears.Value < profile.MinExperienceYears.Value)
        {
            v.AddError(nameof(profile.MaxExperienceYears), "MaxExperienceYears cannot be less than MinExperienceYears.");
        }

        return v;
    }

    private static string NormalizeCompanyName(string name)
        => string.Join(' ', name.Trim().ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));

    private static string ComputePostingDedupeHash(string normalizedCompany, string title, string? url)
    {
        var normalizedTitle = string.Join(' ', title.Trim().ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
        var canonicalUrl = string.Empty;
        if (!string.IsNullOrWhiteSpace(url) && Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri))
            canonicalUrl = $"{uri.Host.ToLowerInvariant()}{uri.AbsolutePath.TrimEnd('/').ToLowerInvariant()}";

        var payload = $"{normalizedCompany}|{normalizedTitle}|{canonicalUrl}";
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(payload)));
    }
}
