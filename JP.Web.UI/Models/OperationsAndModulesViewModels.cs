using System.ComponentModel.DataAnnotations;
using JP.DataAccess.Interface.Models;
using JP.Entities.Applications;
using JP.Entities.Email;
using JP.Entities.Enums;
using JP.Entities.Forms;
using JP.Entities.Identity;
using JP.Entities.Notifications;
using JP.Entities.Operations;

namespace JP.Web.UI.Models;

public sealed class InterviewsIndexViewModel
{
    public IReadOnlyList<Interview> UpcomingInterviews { get; set; } = [];
    public IReadOnlyList<Reminder> PendingReminders { get; set; } = [];
    public IReadOnlyList<Application> RecentApplications { get; set; } = [];
}

public sealed class ScheduleInterviewFormModel
{
    [Required]
    public Guid ApplicationId { get; set; }
    public InterviewKind Kind { get; set; }
    public InterviewStatus Status { get; set; } = InterviewStatus.Confirmed;
    [Required]
    public DateTime ScheduledAtLocal { get; set; } = DateTime.UtcNow.AddDays(2);
    [Required, StringLength(100)]
    public string Timezone { get; set; } = "UTC";
    [Range(1, 1440)]
    public int? DurationMinutes { get; set; } = 45;
    [Url]
    public string? JoinUrl { get; set; }
    [StringLength(50)]
    public string? PhoneNumber { get; set; }
    [StringLength(500)]
    public string? Location { get; set; }
    public bool ScheduleCallReminders { get; set; } = true;
}

public sealed class ScheduleReminderFormModel
{
    public Guid? ApplicationId { get; set; }
    public ReminderKind Kind { get; set; } = ReminderKind.Followup;
    [Required]
    public DateTime DueAtLocal { get; set; } = DateTime.UtcNow.AddDays(3);
    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;
    public string? Message { get; set; }
}

public sealed class EmailIntegrationIndexViewModel
{
    public IReadOnlyList<ConnectedAccount> ConnectedAccounts { get; set; } = [];
    public IReadOnlyList<EmailMessage> MessagesNeedingReview { get; set; } = [];
    public IReadOnlyList<Application> RecentApplications { get; set; } = [];
    public IReadOnlyList<ImportJob> ImportJobs { get; set; } = [];
}

public sealed class ConnectMailboxFormModel
{
    public EmailProvider Provider { get; set; }
    [Required, StringLength(255)]
    public string ProviderAccountId { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(320)]
    public string EmailAddress { get; set; } = string.Empty;
    public string ScopesCsv { get; set; } = "https://www.googleapis.com/auth/gmail.readonly";
    [Required]
    public string AccessTokenPlain { get; set; } = string.Empty;
    public string? RefreshTokenPlain { get; set; }
    [Range(60, 86400)]
    public int TokenLifetimeSeconds { get; set; } = 3600;
}

public sealed class FormEngineIndexViewModel
{
    public IReadOnlyList<Application> RecentApplications { get; set; } = [];
    public FormRun? SelectedRun { get; set; }
}

public sealed class NotificationsIndexViewModel
{
    public PagedResult<Notification> Notifications { get; set; } = new([], 0, 1, 25);
    public IReadOnlyList<NotificationChannel> Channels { get; set; } = [];
    public IReadOnlyList<NotificationPreference> Preferences { get; set; } = [];
    public bool UnreadOnly { get; set; }
}

public sealed class SettingsIndexViewModel
{
    public AppUser? User { get; set; }
    public UserSettingsFormModel SettingsForm { get; set; } = new();
    public PagedResult<AuditLog> AuditLogs { get; set; } = new([], 0, 1, 25);
    public IReadOnlyList<UsageCounter> UsageHistory { get; set; } = [];
}

public sealed class UserSettingsFormModel
{
    public bool AutomationPaused { get; set; }
    public AutomationMode DefaultMode { get; set; } = AutomationMode.Review;
    [Range(1, 500)]
    public int DailyEmailCap { get; set; } = 20;
    [Range(30, 86400)]
    public int MinSendGapSeconds { get; set; } = 120;
    public TimeOnly? QuietHoursStart { get; set; }
    public TimeOnly? QuietHoursEnd { get; set; }
    public DigestFrequency DigestFrequency { get; set; } = DigestFrequency.Daily;
    [Range(1, 3650)]
    public int SnippetRetentionDays { get; set; } = 90;
    public bool StoreFullBodies { get; set; }
}
