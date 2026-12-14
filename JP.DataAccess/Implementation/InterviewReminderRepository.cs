using JP.DataAccess.Interface;
using JP.Entities.Applications;
using JP.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace JP.DataAccess.Implementation;

/// <summary>
/// EF Core 10 implementation for Module E (Interviews &amp; Background Reminders).
/// </summary>
public sealed class InterviewReminderRepository : IInterviewReminderRepository
{
    private readonly ApplicationDbContext _context;

    public InterviewReminderRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Interview?> GetInterviewByIdAsync(Guid userId, Guid interviewId, CancellationToken cancellationToken = default)
        => await _context.Interviews
            .Include(i => i.Application)
            .ThenInclude(a => a.Company)
            .FirstOrDefaultAsync(i => i.UserId == userId && i.Id == interviewId, cancellationToken);

    public async Task<IReadOnlyList<Interview>> GetInterviewsByApplicationAsync(
        Guid userId,
        Guid applicationId,
        CancellationToken cancellationToken = default)
        => await _context.Interviews
            .AsNoTracking()
            .Where(i => i.UserId == userId && i.ApplicationId == applicationId)
            .OrderBy(i => i.ScheduledAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Interview>> GetUpcomingInterviewsAsync(
        Guid userId,
        DateTimeOffset fromUtc,
        DateTimeOffset? toUtc = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Interviews
            .AsNoTracking()
            .Include(i => i.Application)
            .ThenInclude(a => a.Company)
            .Where(i => i.UserId == userId
                        && (i.Status == InterviewStatus.Proposed || i.Status == InterviewStatus.Confirmed)
                        && i.ScheduledAt >= fromUtc);

        if (toUtc.HasValue)
        {
            query = query.Where(i => i.ScheduledAt <= toUtc.Value);
        }

        return await query
            .OrderBy(i => i.ScheduledAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddInterviewAsync(Interview interview, CancellationToken cancellationToken = default)
        => await _context.Interviews.AddAsync(interview, cancellationToken);

    public void UpdateInterview(Interview interview)
        => _context.Interviews.Update(interview);

    public async Task UpdateInterviewStatusAsync(
        Guid userId,
        Guid interviewId,
        InterviewStatus status,
        CancellationToken cancellationToken = default)
    {
        await _context.Interviews
            .Where(i => i.UserId == userId && i.Id == interviewId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(i => i.Status, status),
                cancellationToken);
    }

    public async Task SetCalendarEventIdAsync(
        Guid userId,
        Guid interviewId,
        string calendarEventId,
        CancellationToken cancellationToken = default)
    {
        await _context.Interviews
            .Where(i => i.UserId == userId && i.Id == interviewId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(i => i.CalendarEventId, calendarEventId),
                cancellationToken);
    }

    public async Task<IReadOnlyList<Reminder>> GetPendingRemindersForUserAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _context.Reminders
            .AsNoTracking()
            .Where(r => r.UserId == userId && r.State == ReminderState.Pending)
            .OrderBy(r => r.DueAt)
            .ToListAsync(cancellationToken);

    public async Task AddReminderAsync(Reminder reminder, CancellationToken cancellationToken = default)
        => await _context.Reminders.AddAsync(reminder, cancellationToken);

    public async Task AddRemindersAsync(IEnumerable<Reminder> reminders, CancellationToken cancellationToken = default)
        => await _context.Reminders.AddRangeAsync(reminders, cancellationToken);

    public async Task<IReadOnlyList<Reminder>> ClaimDueRemindersAsync(
        DateTimeOffset nowUtc,
        int batchSize = 50,
        CancellationToken cancellationToken = default)
    {
        var limit = Math.Clamp(batchSize, 1, 500);

        // Uses SQL Server filtered index on (due_at) WHERE state = 'pending' with UPDLOCK/READPAST
        // so concurrent worker instances never process the same reminder simultaneously.
        return await _context.Reminders
            .FromSqlInterpolated($"""
                SELECT TOP ({limit}) *
                FROM reminders WITH (UPDLOCK, READPAST, ROWLOCK)
                WHERE state = 'pending'
                  AND due_at <= {nowUtc}
                ORDER BY due_at ASC
                """)
            .IgnoreQueryFilters()
            .ToListAsync(cancellationToken);
    }

    public async Task MarkReminderFiredAsync(Guid reminderId, DateTimeOffset firedAt, CancellationToken cancellationToken = default)
    {
        await _context.Reminders
            .IgnoreQueryFilters()
            .Where(r => r.Id == reminderId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(r => r.State, ReminderState.Fired)
                    .SetProperty(r => r.FiredAt, firedAt),
                cancellationToken);
    }

    public async Task CancelReminderAsync(Guid userId, Guid reminderId, CancellationToken cancellationToken = default)
    {
        await _context.Reminders
            .Where(r => r.UserId == userId && r.Id == reminderId && r.State == ReminderState.Pending)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(r => r.State, ReminderState.Cancelled),
                cancellationToken);
    }

    public async Task CancelPendingRemindersForApplicationAsync(
        Guid userId,
        Guid applicationId,
        ReminderKind? kind = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Reminders
            .Where(r => r.UserId == userId
                        && r.ApplicationId == applicationId
                        && r.State == ReminderState.Pending);

        if (kind.HasValue)
        {
            query = query.Where(r => r.Kind == kind.Value);
        }

        await query.ExecuteUpdateAsync(
            setters => setters.SetProperty(r => r.State, ReminderState.Cancelled),
            cancellationToken);
    }
}
