using JP.DataAccess.Interface.Models;
using JP.Entities.Applications;
using JP.Entities.Notifications;
using JP.Entities.Operations;

namespace JP.Web.UI.Models;

public sealed class DashboardIndexViewModel
{
    public DashboardSummary Summary { get; set; } = new(
        0,
        new Dictionary<JP.Entities.Enums.ApplicationStatus, int>(),
        0, 0, 0, 0, 0);
    public bool IsAutomationPaused { get; set; }
    public IReadOnlyList<ApplicationDraft> ApprovalQueue { get; set; } = [];
    public IReadOnlyList<Interview> UpcomingInterviews { get; set; } = [];
    public IReadOnlyList<Notification> RecentNotifications { get; set; } = [];
    public UsageCounter? TodayUsage { get; set; }
}

public sealed class AnalyticsViewModel
{
    public DashboardSummary Summary { get; set; } = new(
        0,
        new Dictionary<JP.Entities.Enums.ApplicationStatus, int>(),
        0, 0, 0, 0, 0);
    public IReadOnlyList<ResponseRateMetric> ByCv { get; set; } = [];
    public IReadOnlyList<ResponseRateMetric> ByMethod { get; set; } = [];
    public IReadOnlyList<ResponseRateMetric> BySource { get; set; } = [];
    public IReadOnlyList<UsageCounter> UsageHistory { get; set; } = [];
}
