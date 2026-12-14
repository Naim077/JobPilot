using JP.Entities.Applications;
using JP.Entities.Automation;
using JP.Entities.Discovery;
using JP.Entities.Email;
using JP.Entities.Enums;
using JP.Entities.Forms;
using JP.Entities.Identity;
using JP.Entities.Notifications;
using JP.Entities.Profiles;

namespace JP.DataAccess.Interface.Models;

/// <summary>
/// Generic paginated result returned by list/search database queries.
/// </summary>
public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize);

/// <summary>
/// Filter criteria for querying a user's job inbox.
/// </summary>
public sealed record JobPostingFilter(
    JobPostingState? State = null,
    JobType? JobType = null,
    bool? IsRemote = null,
    JobApplicationMethod? ApplicationMethod = null,
    short? MinMatchScore = null,
    string? SearchText = null,
    bool ExcludeBlockedCompanies = true,
    int Page = 1,
    int PageSize = 25);

/// <summary>
/// Filter criteria for the application tracker table and Kanban views.
/// </summary>
public sealed record ApplicationTrackerFilter(
    IReadOnlyCollection<ApplicationStatus>? Statuses = null,
    Guid? CompanyId = null,
    ApplicationSubmissionMethod? Method = null,
    ApplicationSource? Source = null,
    string? SearchText = null,
    DateTimeOffset? AppliedFrom = null,
    DateTimeOffset? AppliedTo = null,
    int Page = 1,
    int PageSize = 25);

/// <summary>
/// Aggregated KPI snapshot for the JobPilot dashboard (FR-9.1).
/// </summary>
public sealed record DashboardSummary(
    int TotalApplications,
    IReadOnlyDictionary<ApplicationStatus, int> ApplicationsByStatus,
    int RepliesThisWeek,
    int PendingApprovals,
    int ItemsNeedingUserAction,
    int UpcomingInterviewsCount,
    int UnreadNotificationsCount);

/// <summary>
/// Response rate analytics grouped by CV variant, submission method, or source (FR-9.2).
/// </summary>
public sealed record ResponseRateMetric(
    string GroupKey,
    string GroupLabel,
    int TotalSent,
    int RepliedCount,
    int InterviewCount,
    int OfferCount,
    double ResponseRatePercent,
    double? AverageHoursToFirstReply);

/// <summary>
/// Complete user-owned dataset for GDPR/data portability export (FR-10.5).
/// </summary>
public sealed record UserExportSnapshot(
    AppUser User,
    UserSettings? Settings,
    Profile? Profile,
    IReadOnlyList<ProfileEducation> Educations,
    IReadOnlyList<ProfileExperience> Experiences,
    IReadOnlyList<ProfileProject> Projects,
    IReadOnlyList<ProfileSkill> Skills,
    IReadOnlyList<Document> Documents,
    IReadOnlyList<AnswerBankItem> AnswerBankItems,
    IReadOnlyList<SearchProfile> SearchProfiles,
    IReadOnlyList<JobPosting> JobPostings,
    IReadOnlyList<AutomationRule> AutomationRules,
    IReadOnlyList<Application> Applications,
    IReadOnlyList<ApplicationDraft> Drafts,
    IReadOnlyList<ApplicationEvent> Events,
    IReadOnlyList<Contact> Contacts,
    IReadOnlyList<Interview> Interviews,
    IReadOnlyList<Reminder> Reminders,
    IReadOnlyList<FormRun> FormRuns,
    IReadOnlyList<Notification> Notifications);
