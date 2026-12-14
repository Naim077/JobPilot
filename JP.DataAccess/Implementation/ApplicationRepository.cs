using JP.DataAccess.Interface;
using JP.DataAccess.Interface.Models;
using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace JP.DataAccess.Implementation;

/// <summary>
/// EF Core 10 implementation for Module E (Applications, Drafts, Timeline Events &amp; HR Contacts).
/// </summary>
public sealed class ApplicationRepository : Repository<Application>, IApplicationRepository
{
    public ApplicationRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<bool> ExistsByPostingAsync(Guid userId, Guid postingId, CancellationToken cancellationToken = default)
        => await Context.Applications
            .AnyAsync(a => a.UserId == userId && a.PostingId == postingId && a.DeletedAt == null, cancellationToken);

    public async Task<bool> ExistsByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
        => await Context.Applications
            .IgnoreQueryFilters()
            .AnyAsync(a => a.IdempotencyKey == idempotencyKey, cancellationToken);

    public async Task<PagedResult<Application>> GetTrackerAsync(
        Guid userId,
        ApplicationTrackerFilter filter,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 200);

        var query = Context.Applications
            .AsNoTracking()
            .Include(a => a.Company)
            .Include(a => a.CvDocument)
            .Include(a => a.Contact)
            .Where(a => a.UserId == userId && a.DeletedAt == null);

        if (filter.Statuses is { Count: > 0 })
        {
            query = query.Where(a => filter.Statuses.Contains(a.Status));
        }

        if (filter.CompanyId.HasValue)
        {
            query = query.Where(a => a.CompanyId == filter.CompanyId.Value);
        }

        if (filter.Method.HasValue)
        {
            query = query.Where(a => a.Method == filter.Method.Value);
        }

        if (filter.Source.HasValue)
        {
            query = query.Where(a => a.Source == filter.Source.Value);
        }

        if (filter.AppliedFrom.HasValue)
        {
            query = query.Where(a => a.AppliedAt >= filter.AppliedFrom.Value);
        }

        if (filter.AppliedTo.HasValue)
        {
            query = query.Where(a => a.AppliedAt <= filter.AppliedTo.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var pattern = $"%{filter.SearchText.Trim()}%";
            query = query.Where(a =>
                EF.Functions.Like(a.RoleTitle, pattern) ||
                EF.Functions.Like(a.Company.Name, pattern));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(a => a.LastActivityAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Application>(items, totalCount, page, pageSize);
    }

    public async Task<Application?> GetDetailsAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken = default)
        => await Context.Applications
            .AsNoTracking()
            .AsSplitQuery()
            .Include(a => a.Company)
            .Include(a => a.Posting)
            .Include(a => a.CvDocument)
            .Include(a => a.Contact)
            .Include(a => a.Drafts.OrderByDescending(d => d.CreatedAt))
            .Include(a => a.Events.OrderByDescending(e => e.OccurredAt))
            .Include(a => a.Interviews.OrderBy(i => i.ScheduledAt))
            .Include(a => a.FormRuns.OrderByDescending(f => f.StartedAt))
            .Include(a => a.EmailThreads.OrderByDescending(t => t.LastMessageAt))
            .FirstOrDefaultAsync(a => a.UserId == userId && a.Id == applicationId && a.DeletedAt == null, cancellationToken);

    public async Task<IReadOnlyList<Application>> FindCandidateApplicationsForMatchingAsync(
        Guid userId,
        string? companyDomain,
        string? companyName,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Applications
            .AsNoTracking()
            .Include(a => a.Company)
            .Where(a => a.UserId == userId && a.DeletedAt == null);

        if (!string.IsNullOrWhiteSpace(companyDomain) && !string.IsNullOrWhiteSpace(companyName))
        {
            var domain = companyDomain.Trim().ToLowerInvariant();
            var namePattern = $"%{companyName.Trim()}%";
            query = query.Where(a =>
                (a.Company.Domain != null && a.Company.Domain.ToLower() == domain) ||
                EF.Functions.Like(a.Company.Name, namePattern));
        }
        else if (!string.IsNullOrWhiteSpace(companyDomain))
        {
            var domain = companyDomain.Trim().ToLowerInvariant();
            query = query.Where(a => a.Company.Domain != null && a.Company.Domain.ToLower() == domain);
        }
        else if (!string.IsNullOrWhiteSpace(companyName))
        {
            var namePattern = $"%{companyName.Trim()}%";
            query = query.Where(a => EF.Functions.Like(a.Company.Name, namePattern));
        }

        return await query
            .OrderByDescending(a => a.LastActivityAt)
            .Take(20)
            .ToListAsync(cancellationToken);
    }

    public async Task TransitionStatusAsync(
        Guid userId,
        Guid applicationId,
        ApplicationStatus newStatus,
        EventActor actor,
        string eventType,
        ApplicationEventPayload? payload = null,
        DateTimeOffset? appliedAt = null,
        CancellationToken cancellationToken = default)
    {
        var application = await Context.Applications
            .FirstOrDefaultAsync(a => a.UserId == userId && a.Id == applicationId && a.DeletedAt == null, cancellationToken)
            ?? throw new InvalidOperationException($"Application '{applicationId}' was not found for user '{userId}'.");

        var now = DateTimeOffset.UtcNow;
        var previousStatus = application.Status;

        application.Status = newStatus;
        application.LastActivityAt = now;
        application.UpdatedAt = now;

        if (appliedAt.HasValue && application.AppliedAt is null)
        {
            application.AppliedAt = appliedAt.Value;
        }

        var timelineEvent = new ApplicationEvent
        {
            UserId = userId,
            ApplicationId = applicationId,
            Type = eventType,
            Actor = actor,
            FromStatus = previousStatus,
            ToStatus = newStatus,
            Payload = payload,
            OccurredAt = now
        };

        await Context.ApplicationEvents.AddAsync(timelineEvent, cancellationToken);
    }

    public async Task SoftDeleteAsync(Guid userId, Guid applicationId, DateTimeOffset deletedAt, CancellationToken cancellationToken = default)
    {
        await Context.Applications
            .Where(a => a.UserId == userId && a.Id == applicationId && a.DeletedAt == null)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(a => a.DeletedAt, deletedAt)
                    .SetProperty(a => a.UpdatedAt, deletedAt),
                cancellationToken);
    }

    public async Task<ApplicationDraft?> GetDraftByIdAsync(Guid userId, Guid draftId, CancellationToken cancellationToken = default)
        => await Context.ApplicationDrafts
            .Include(d => d.Application)
            .ThenInclude(a => a.Company)
            .FirstOrDefaultAsync(d => d.UserId == userId && d.Id == draftId, cancellationToken);

    public async Task<IReadOnlyList<ApplicationDraft>> GetDraftsByApplicationAsync(
        Guid userId,
        Guid applicationId,
        CancellationToken cancellationToken = default)
        => await Context.ApplicationDrafts
            .AsNoTracking()
            .Where(d => d.UserId == userId && d.ApplicationId == applicationId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ApplicationDraft>> GetApprovalQueueAsync(Guid userId, CancellationToken cancellationToken = default)
        => await Context.ApplicationDrafts
            .AsNoTracking()
            .Include(d => d.Application)
            .ThenInclude(a => a.Company)
            .Where(d => d.UserId == userId && d.Status == DraftStatus.NeedsApproval)
            .OrderBy(d => d.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task AddDraftAsync(ApplicationDraft draft, CancellationToken cancellationToken = default)
        => await Context.ApplicationDrafts.AddAsync(draft, cancellationToken);

    public void UpdateDraft(ApplicationDraft draft)
        => Context.ApplicationDrafts.Update(draft);

    public async Task<bool> TryClaimDraftForSendingAsync(Guid draftId, CancellationToken cancellationToken = default)
    {
        // Atomic SQL Server conditional UPDATE: only one worker can transition approved -> sending.
        var affectedRows = await Context.ApplicationDrafts
            .IgnoreQueryFilters()
            .Where(d => d.Id == draftId && d.Status == DraftStatus.Approved)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(d => d.Status, DraftStatus.Sending),
                cancellationToken);

        return affectedRows == 1;
    }

    public async Task MarkDraftSentAsync(
        Guid draftId,
        string providerMessageId,
        DateTimeOffset sentAt,
        CancellationToken cancellationToken = default)
    {
        await Context.ApplicationDrafts
            .IgnoreQueryFilters()
            .Where(d => d.Id == draftId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(d => d.Status, DraftStatus.Sent)
                    .SetProperty(d => d.ProviderMessageId, providerMessageId)
                    .SetProperty(d => d.SentAt, sentAt)
                    .SetProperty(d => d.Error, (string?)null),
                cancellationToken);
    }

    public async Task MarkDraftFailedAsync(Guid draftId, string error, CancellationToken cancellationToken = default)
    {
        await Context.ApplicationDrafts
            .IgnoreQueryFilters()
            .Where(d => d.Id == draftId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(d => d.Status, DraftStatus.Failed)
                    .SetProperty(d => d.Error, error),
                cancellationToken);
    }

    public async Task AppendEventAsync(ApplicationEvent applicationEvent, CancellationToken cancellationToken = default)
        => await Context.ApplicationEvents.AddAsync(applicationEvent, cancellationToken);

    public async Task<IReadOnlyList<ApplicationEvent>> GetTimelineAsync(
        Guid userId,
        Guid applicationId,
        CancellationToken cancellationToken = default)
        => await Context.ApplicationEvents
            .AsNoTracking()
            .Where(e => e.UserId == userId && e.ApplicationId == applicationId)
            .OrderByDescending(e => e.OccurredAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Contact>> GetContactsByCompanyAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken = default)
        => await Context.Contacts
            .AsNoTracking()
            .Where(c => c.UserId == userId && c.CompanyId == companyId)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

    public async Task<Contact?> FindContactByEmailAsync(Guid userId, string email, CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return await Context.Contacts
            .FirstOrDefaultAsync(c => c.UserId == userId && c.Email != null && c.Email.ToLower() == normalized, cancellationToken);
    }

    public async Task<Contact?> FindContactByPhoneAsync(Guid userId, string normalizedPhone, CancellationToken cancellationToken = default)
        => await Context.Contacts
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.UserId == userId && c.Phone == normalizedPhone, cancellationToken);

    public async Task<Contact> UpsertContactAsync(Contact contact, CancellationToken cancellationToken = default)
    {
        Contact? existing = null;
        if (!string.IsNullOrWhiteSpace(contact.Email))
        {
            var normalized = contact.Email.Trim().ToLowerInvariant();
            existing = await Context.Contacts
                .FirstOrDefaultAsync(
                    c => c.UserId == contact.UserId && c.Email != null && c.Email.ToLower() == normalized,
                    cancellationToken);
        }

        if (existing is null)
        {
            await Context.Contacts.AddAsync(contact, cancellationToken);
            return contact;
        }

        existing.Name = string.IsNullOrWhiteSpace(contact.Name) ? existing.Name : contact.Name;
        existing.Phone = contact.Phone ?? existing.Phone;
        existing.JobTitle = contact.JobTitle ?? existing.JobTitle;
        existing.CompanyId = contact.CompanyId;
        return existing;
    }
}
