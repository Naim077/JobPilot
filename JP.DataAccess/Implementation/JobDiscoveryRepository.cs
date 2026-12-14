using JP.DataAccess.Interface;
using JP.DataAccess.Interface.Models;
using JP.Entities.Discovery;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace JP.DataAccess.Implementation;

/// <summary>
/// EF Core 10 implementation for Module C (Job Discovery, Deduplication, Full-Text Search &amp; Blocklist).
/// </summary>
public sealed class JobDiscoveryRepository : IJobDiscoveryRepository
{
    private readonly ApplicationDbContext _context;

    public JobDiscoveryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Company?> GetCompanyByIdAsync(Guid companyId, CancellationToken cancellationToken = default)
        => await _context.Companies
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == companyId, cancellationToken);

    public async Task<Company?> FindCompanyByNormalizedNameAsync(string normalizedName, CancellationToken cancellationToken = default)
        => await _context.Companies
            .FirstOrDefaultAsync(c => c.NormalizedName == normalizedName, cancellationToken);

    public async Task<Company?> FindCompanyByDomainAsync(string domain, CancellationToken cancellationToken = default)
        => await _context.Companies
            .FirstOrDefaultAsync(c => c.Domain == domain, cancellationToken);

    public async Task<Company> GetOrCreateCompanyAsync(Company company, CancellationToken cancellationToken = default)
    {
        var existing = await _context.Companies
            .FirstOrDefaultAsync(c => c.NormalizedName == company.NormalizedName, cancellationToken);

        if (existing is not null)
        {
            if (string.IsNullOrWhiteSpace(existing.Domain) && !string.IsNullOrWhiteSpace(company.Domain))
            {
                existing.Domain = company.Domain;
            }

            if (string.IsNullOrWhiteSpace(existing.Website) && !string.IsNullOrWhiteSpace(company.Website))
            {
                existing.Website = company.Website;
            }

            return existing;
        }

        await _context.Companies.AddAsync(company, cancellationToken);
        return company;
    }

    public async Task<IReadOnlyList<JobSource>> GetEnabledSourcesAsync(Guid? userId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.JobSources
            .AsNoTracking()
            .Where(s => s.IsEnabled);

        query = userId.HasValue
            ? query.Where(s => s.UserId == null || s.UserId == userId.Value)
            : query.Where(s => s.UserId == null);

        return await query
            .OrderBy(s => s.LastRunAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<JobSource?> GetJobSourceByIdAsync(Guid sourceId, CancellationToken cancellationToken = default)
        => await _context.JobSources
            .FirstOrDefaultAsync(s => s.Id == sourceId, cancellationToken);

    public async Task AddJobSourceAsync(JobSource source, CancellationToken cancellationToken = default)
        => await _context.JobSources.AddAsync(source, cancellationToken);

    public void UpdateJobSource(JobSource source)
        => _context.JobSources.Update(source);

    public async Task UpdateSourceRunResultAsync(
        Guid sourceId,
        DateTimeOffset runAt,
        string status,
        string? error = null,
        CancellationToken cancellationToken = default)
    {
        await _context.JobSources
            .Where(s => s.Id == sourceId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(s => s.LastRunAt, runAt)
                    .SetProperty(s => s.LastStatus, status)
                    .SetProperty(s => s.LastError, error),
                cancellationToken);
    }

    public async Task<IReadOnlyList<SearchProfile>> GetSearchProfilesAsync(
        Guid userId,
        bool activeOnly = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.SearchProfiles
            .AsNoTracking()
            .Where(p => p.UserId == userId);

        if (activeOnly)
        {
            query = query.Where(p => p.IsActive);
        }

        return await query
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<SearchProfile?> GetSearchProfileByIdAsync(Guid userId, Guid searchProfileId, CancellationToken cancellationToken = default)
        => await _context.SearchProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId && p.Id == searchProfileId, cancellationToken);

    public async Task AddSearchProfileAsync(SearchProfile profile, CancellationToken cancellationToken = default)
        => await _context.SearchProfiles.AddAsync(profile, cancellationToken);

    public void UpdateSearchProfile(SearchProfile profile)
        => _context.SearchProfiles.Update(profile);

    public void RemoveSearchProfile(SearchProfile profile)
        => _context.SearchProfiles.Remove(profile);

    public async Task<JobPosting?> GetPostingByIdAsync(Guid userId, Guid postingId, CancellationToken cancellationToken = default)
        => await _context.JobPostings
            .AsNoTracking()
            .Include(p => p.Company)
            .Include(p => p.Source)
            .FirstOrDefaultAsync(p => p.UserId == userId && p.Id == postingId, cancellationToken);

    public async Task<JobPosting?> FindPostingByDedupeHashAsync(Guid userId, string dedupeHash, CancellationToken cancellationToken = default)
        => await _context.JobPostings
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId && p.DedupeHash == dedupeHash, cancellationToken);

    public async Task<bool> PostingExistsByDedupeHashAsync(Guid userId, string dedupeHash, CancellationToken cancellationToken = default)
        => await _context.JobPostings
            .AnyAsync(p => p.UserId == userId && p.DedupeHash == dedupeHash, cancellationToken);

    public async Task<PagedResult<JobPosting>> SearchPostingsAsync(
        Guid userId,
        JobPostingFilter filter,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 200);

        var query = _context.JobPostings
            .AsNoTracking()
            .Include(p => p.Company)
            .Where(p => p.UserId == userId);

        if (filter.State.HasValue)
        {
            query = query.Where(p => p.State == filter.State.Value);
        }

        if (filter.JobType.HasValue)
        {
            query = query.Where(p => p.JobType == filter.JobType.Value);
        }

        if (filter.IsRemote.HasValue)
        {
            query = query.Where(p => p.IsRemote == filter.IsRemote.Value);
        }

        if (filter.ApplicationMethod.HasValue)
        {
            query = query.Where(p => p.ApplicationMethod == filter.ApplicationMethod.Value);
        }

        if (filter.MinMatchScore.HasValue)
        {
            query = query.Where(p => p.MatchScore >= filter.MinMatchScore.Value);
        }

        if (filter.ExcludeBlockedCompanies)
        {
            query = query.Where(p => !_context.CompanyBlocklist
                .Any(b => b.UserId == userId && b.CompanyId == p.CompanyId));
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var pattern = $"%{filter.SearchText.Trim()}%";
            query = query.Where(p =>
                EF.Functions.Like(p.Title, pattern) ||
                (p.Location != null && EF.Functions.Like(p.Location, pattern)) ||
                EF.Functions.Like(p.Description, pattern));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.MatchScore ?? -1)
            .ThenByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<JobPosting>(items, totalCount, page, pageSize);
    }

    public async Task AddPostingAsync(JobPosting posting, CancellationToken cancellationToken = default)
        => await _context.JobPostings.AddAsync(posting, cancellationToken);

    public async Task UpdatePostingStateAsync(Guid userId, Guid postingId, JobPostingState newState, CancellationToken cancellationToken = default)
    {
        await _context.JobPostings
            .Where(p => p.UserId == userId && p.Id == postingId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(p => p.State, newState),
                cancellationToken);
    }

    public async Task UpdatePostingMatchScoreAsync(
        Guid userId,
        Guid postingId,
        short matchScore,
        MatchExplanation explanation,
        CancellationToken cancellationToken = default)
    {
        var posting = await _context.JobPostings
            .FirstOrDefaultAsync(p => p.UserId == userId && p.Id == postingId, cancellationToken);

        if (posting is null)
        {
            return;
        }

        posting.MatchScore = matchScore;
        posting.MatchExplanation = explanation;
    }

    public async Task<int> MarkExpiredPostingsAsync(DateOnly todayUtc, CancellationToken cancellationToken = default)
    {
        return await _context.JobPostings
            .IgnoreQueryFilters()
            .Where(p => p.Deadline.HasValue
                        && p.Deadline.Value < todayUtc
                        && (p.State == JobPostingState.New || p.State == JobPostingState.Saved))
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(p => p.State, JobPostingState.Expired),
                cancellationToken);
    }

    public async Task<IReadOnlyList<CompanyBlocklistEntry>> GetBlockedCompaniesAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.CompanyBlocklist
            .AsNoTracking()
            .Include(b => b.Company)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<bool> IsCompanyBlockedAsync(Guid userId, Guid companyId, CancellationToken cancellationToken = default)
        => await _context.CompanyBlocklist
            .AnyAsync(b => b.UserId == userId && b.CompanyId == companyId, cancellationToken);

    public async Task BlockCompanyAsync(CompanyBlocklistEntry entry, CancellationToken cancellationToken = default)
    {
        var existing = await _context.CompanyBlocklist
            .FirstOrDefaultAsync(b => b.UserId == entry.UserId && b.CompanyId == entry.CompanyId, cancellationToken);

        if (existing is null)
        {
            await _context.CompanyBlocklist.AddAsync(entry, cancellationToken);
            return;
        }

        existing.Reason = entry.Reason;
    }

    public async Task UnblockCompanyAsync(Guid userId, Guid companyId, CancellationToken cancellationToken = default)
    {
        await _context.CompanyBlocklist
            .Where(b => b.UserId == userId && b.CompanyId == companyId)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
