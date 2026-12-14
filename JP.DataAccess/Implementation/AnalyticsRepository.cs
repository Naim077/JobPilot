using JP.DataAccess.Interface;
using JP.DataAccess.Interface.Models;
using JP.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace JP.DataAccess.Implementation;

/// <summary>
/// Read-only cross-module analytics, dashboard KPIs (FR-9.1, FR-9.2), and full user export queries (FR-10.5).
/// </summary>
public sealed class AnalyticsRepository : IAnalyticsRepository
{
    private static readonly ApplicationStatus[] RepliedStatuses =
    [
        ApplicationStatus.Acknowledged,
        ApplicationStatus.UnderReview,
        ApplicationStatus.InterviewScheduled,
        ApplicationStatus.Interviewed,
        ApplicationStatus.Offer,
        ApplicationStatus.Rejected
    ];

    private static readonly ApplicationStatus[] InterviewStatuses =
    [
        ApplicationStatus.InterviewScheduled,
        ApplicationStatus.Interviewed,
        ApplicationStatus.Offer
    ];

    private static readonly ApplicationStatus[] SentStatuses =
    [
        ApplicationStatus.Applied,
        ApplicationStatus.Acknowledged,
        ApplicationStatus.UnderReview,
        ApplicationStatus.InterviewScheduled,
        ApplicationStatus.Interviewed,
        ApplicationStatus.Offer,
        ApplicationStatus.Rejected,
        ApplicationStatus.Withdrawn,
        ApplicationStatus.NoResponse
    ];

    private readonly ApplicationDbContext _context;

    public AnalyticsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummary> GetDashboardSummaryAsync(
        Guid userId,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken = default)
    {
        var weekAgo = nowUtc.AddDays(-7);

        var statusCounts = await _context.Applications
            .AsNoTracking()
            .Where(a => a.UserId == userId && a.DeletedAt == null)
            .GroupBy(a => a.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count, cancellationToken);

        var totalApplications = statusCounts.Values.Sum();

        var repliesThisWeek = await _context.EmailMessages
            .AsNoTracking()
            .CountAsync(
                m => m.UserId == userId
                     && m.Direction == MessageDirection.Inbound
                     && m.ReceivedAt >= weekAgo
                     && m.Classification != null
                     && m.Classification != EmailClassification.Irrelevant,
                cancellationToken);

        var pendingApprovals = await _context.ApplicationDrafts
            .AsNoTracking()
            .CountAsync(d => d.UserId == userId && d.Status == DraftStatus.NeedsApproval, cancellationToken);

        var itemsNeedingUserAction = statusCounts.GetValueOrDefault(ApplicationStatus.NeedsUserAction, 0);

        var upcomingInterviewsCount = await _context.Interviews
            .AsNoTracking()
            .CountAsync(
                i => i.UserId == userId
                     && (i.Status == InterviewStatus.Proposed || i.Status == InterviewStatus.Confirmed)
                     && i.ScheduledAt >= nowUtc,
                cancellationToken);

        var unreadNotificationsCount = await _context.Notifications
            .AsNoTracking()
            .CountAsync(n => n.UserId == userId && n.ReadAt == null, cancellationToken);

        return new DashboardSummary(
            TotalApplications: totalApplications,
            ApplicationsByStatus: statusCounts,
            RepliesThisWeek: repliesThisWeek,
            PendingApprovals: pendingApprovals,
            ItemsNeedingUserAction: itemsNeedingUserAction,
            UpcomingInterviewsCount: upcomingInterviewsCount,
            UnreadNotificationsCount: unreadNotificationsCount);
    }

    public async Task<IReadOnlyList<ResponseRateMetric>> GetResponseRateByCvAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var rows = await LoadSentApplicationAnalyticsAsync(userId, cancellationToken);
        return BuildMetrics(
            rows,
            r => r.CvDocumentId?.ToString() ?? "none",
            r => r.CvLabel ?? "No CV Attached");
    }

    public async Task<IReadOnlyList<ResponseRateMetric>> GetResponseRateByMethodAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var rows = await LoadSentApplicationAnalyticsAsync(userId, cancellationToken);
        return BuildMetrics(
            rows,
            r => r.Method.ToString(),
            r => r.Method.ToString());
    }

    public async Task<IReadOnlyList<ResponseRateMetric>> GetResponseRateBySourceAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var rows = await LoadSentApplicationAnalyticsAsync(userId, cancellationToken);
        return BuildMetrics(
            rows,
            r => r.SourceName ?? r.Source.ToString(),
            r => r.SourceName ?? r.Source.ToString());
    }

    public async Task<UserExportSnapshot?> GetUserExportSnapshotAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null)
        {
            return null;
        }

        var settings = await _context.UserSettings.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
        var profile = await _context.Profiles.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
        var educations = await _context.ProfileEducations.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var experiences = await _context.ProfileExperiences.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var projects = await _context.ProfileProjects.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var skills = await _context.ProfileSkills.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var documents = await _context.Documents.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var answerBank = await _context.AnswerBankItems.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var searchProfiles = await _context.SearchProfiles.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var jobPostings = await _context.JobPostings.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var rules = await _context.AutomationRules.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var applications = await _context.Applications.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var drafts = await _context.ApplicationDrafts.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var events = await _context.ApplicationEvents.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var contacts = await _context.Contacts.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var interviews = await _context.Interviews.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var reminders = await _context.Reminders.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var formRuns = await _context.FormRuns.AsNoTracking().Include(f => f.Steps).Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        var notifications = await _context.Notifications.AsNoTracking().Where(x => x.UserId == userId).ToListAsync(cancellationToken);

        return new UserExportSnapshot(
            User: user,
            Settings: settings,
            Profile: profile,
            Educations: educations,
            Experiences: experiences,
            Projects: projects,
            Skills: skills,
            Documents: documents,
            AnswerBankItems: answerBank,
            SearchProfiles: searchProfiles,
            JobPostings: jobPostings,
            AutomationRules: rules,
            Applications: applications,
            Drafts: drafts,
            Events: events,
            Contacts: contacts,
            Interviews: interviews,
            Reminders: reminders,
            FormRuns: formRuns,
            Notifications: notifications);
    }

    private async Task<List<SentApplicationRow>> LoadSentApplicationAnalyticsAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await _context.Applications
            .AsNoTracking()
            .Where(a => a.UserId == userId && a.DeletedAt == null && SentStatuses.Contains(a.Status))
            .Select(a => new SentApplicationRow(
                a.CvDocumentId,
                a.CvDocument != null ? a.CvDocument.Label : null,
                a.Method,
                a.Source,
                a.Posting != null && a.Posting.Source != null ? a.Posting.Source.Name : null,
                a.Status,
                a.AppliedAt,
                a.Events
                    .Where(e => e.ToStatus.HasValue && RepliedStatuses.Contains(e.ToStatus.Value))
                    .OrderBy(e => e.OccurredAt)
                    .Select(e => (DateTimeOffset?)e.OccurredAt)
                    .FirstOrDefault()))
            .ToListAsync(cancellationToken);
    }

    private static IReadOnlyList<ResponseRateMetric> BuildMetrics(
        List<SentApplicationRow> rows,
        Func<SentApplicationRow, string> keySelector,
        Func<SentApplicationRow, string> labelSelector)
    {
        return rows
            .GroupBy(keySelector)
            .Select(group =>
            {
                var total = group.Count();
                var replied = group.Count(r => RepliedStatuses.Contains(r.Status) || r.FirstReplyAt.HasValue);
                var interviews = group.Count(r => InterviewStatuses.Contains(r.Status));
                var offers = group.Count(r => r.Status == ApplicationStatus.Offer);

                var replyHours = group
                    .Where(r => r.AppliedAt.HasValue && r.FirstReplyAt.HasValue && r.FirstReplyAt.Value >= r.AppliedAt.Value)
                    .Select(r => (r.FirstReplyAt!.Value - r.AppliedAt!.Value).TotalHours)
                    .ToList();

                var avgHours = replyHours.Count > 0 ? Math.Round(replyHours.Average(), 2) : (double?)null;
                var rate = total > 0 ? Math.Round((double)replied / total * 100.0, 2) : 0.0;

                return new ResponseRateMetric(
                    GroupKey: group.Key,
                    GroupLabel: labelSelector(group.First()),
                    TotalSent: total,
                    RepliedCount: replied,
                    InterviewCount: interviews,
                    OfferCount: offers,
                    ResponseRatePercent: rate,
                    AverageHoursToFirstReply: avgHours);
            })
            .OrderByDescending(m => m.ResponseRatePercent)
            .ThenByDescending(m => m.TotalSent)
            .ToList();
    }

    private sealed record SentApplicationRow(
        Guid? CvDocumentId,
        string? CvLabel,
        ApplicationSubmissionMethod Method,
        ApplicationSource Source,
        string? SourceName,
        ApplicationStatus Status,
        DateTimeOffset? AppliedAt,
        DateTimeOffset? FirstReplyAt);
}
