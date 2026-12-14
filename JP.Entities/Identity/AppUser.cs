using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JP.Entities.Common;
using JP.Entities.Applications;
using JP.Entities.Automation;
using JP.Entities.Discovery;
using JP.Entities.Email;
using JP.Entities.Forms;
using JP.Entities.Notifications;
using JP.Entities.Operations;
using JP.Entities.Profiles;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JP.Entities.Identity;

/// <summary>
/// Application user extending ASP.NET Core Identity (<c>app_users</c>).
/// Uses UUIDv7 keys (<see cref="Guid.CreateVersion7()"/>) and cascades deletion across owned tables.
/// </summary>
[Table("app_users")]
[Index(nameof(Email), IsUnique = true)]
public class AppUser : IdentityUser<Guid>, ISoftDeletable
{
    [Key]
    [Column("id")]
    public override Guid Id { get; set; } = Guid.CreateVersion7();

    [Required]
    [MaxLength(320)]
    [Column("email", TypeName = "nvarchar(320)")]
    public override string? Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    [Column("display_name")]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("timezone", TypeName = "nvarchar(100)")]
    public string Timezone { get; set; } = "UTC";

    [Column("created_at", TypeName = "datetimeoffset")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("last_login_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? LastLoginAt { get; set; }

    [Column("deleted_at", TypeName = "datetimeoffset")]
    public DateTimeOffset? DeletedAt { get; set; }

    // 1:1 Navigation Properties
    [InverseProperty(nameof(UserSettings.User))]
    public virtual UserSettings? Settings { get; set; }

    [InverseProperty(nameof(Profile.User))]
    public virtual Profile? Profile { get; set; }

    // 1:N Navigation Properties
    [InverseProperty(nameof(ProfileEducation.User))]
    public virtual ICollection<ProfileEducation> Educations { get; set; } = new List<ProfileEducation>();

    [InverseProperty(nameof(ProfileExperience.User))]
    public virtual ICollection<ProfileExperience> Experiences { get; set; } = new List<ProfileExperience>();

    [InverseProperty(nameof(ProfileProject.User))]
    public virtual ICollection<ProfileProject> Projects { get; set; } = new List<ProfileProject>();

    [InverseProperty(nameof(ProfileSkill.User))]
    public virtual ICollection<ProfileSkill> Skills { get; set; } = new List<ProfileSkill>();

    [InverseProperty(nameof(Document.User))]
    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    [InverseProperty(nameof(AnswerBankItem.User))]
    public virtual ICollection<AnswerBankItem> AnswerBankItems { get; set; } = new List<AnswerBankItem>();

    [InverseProperty(nameof(JobSource.User))]
    public virtual ICollection<JobSource> JobSources { get; set; } = new List<JobSource>();

    [InverseProperty(nameof(SearchProfile.User))]
    public virtual ICollection<SearchProfile> SearchProfiles { get; set; } = new List<SearchProfile>();

    [InverseProperty(nameof(JobPosting.User))]
    public virtual ICollection<JobPosting> JobPostings { get; set; } = new List<JobPosting>();

    [InverseProperty(nameof(CompanyBlocklistEntry.User))]
    public virtual ICollection<CompanyBlocklistEntry> BlockedCompanies { get; set; } = new List<CompanyBlocklistEntry>();

    [InverseProperty(nameof(AutomationRule.User))]
    public virtual ICollection<AutomationRule> AutomationRules { get; set; } = new List<AutomationRule>();

    [InverseProperty(nameof(Application.User))]
    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    [InverseProperty(nameof(ApplicationDraft.User))]
    public virtual ICollection<ApplicationDraft> ApplicationDrafts { get; set; } = new List<ApplicationDraft>();

    [InverseProperty(nameof(ApplicationEvent.User))]
    public virtual ICollection<ApplicationEvent> ApplicationEvents { get; set; } = new List<ApplicationEvent>();

    [InverseProperty(nameof(Contact.User))]
    public virtual ICollection<Contact> Contacts { get; set; } = new List<Contact>();

    [InverseProperty(nameof(Interview.User))]
    public virtual ICollection<Interview> Interviews { get; set; } = new List<Interview>();

    [InverseProperty(nameof(Reminder.User))]
    public virtual ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

    [InverseProperty(nameof(ConnectedAccount.User))]
    public virtual ICollection<ConnectedAccount> ConnectedAccounts { get; set; } = new List<ConnectedAccount>();

    [InverseProperty(nameof(EmailThread.User))]
    public virtual ICollection<EmailThread> EmailThreads { get; set; } = new List<EmailThread>();

    [InverseProperty(nameof(EmailMessage.User))]
    public virtual ICollection<EmailMessage> EmailMessages { get; set; } = new List<EmailMessage>();

    [InverseProperty(nameof(ImportJob.User))]
    public virtual ICollection<ImportJob> ImportJobs { get; set; } = new List<ImportJob>();

    [InverseProperty(nameof(FormRun.User))]
    public virtual ICollection<FormRun> FormRuns { get; set; } = new List<FormRun>();

    [InverseProperty(nameof(NotificationChannel.User))]
    public virtual ICollection<NotificationChannel> NotificationChannels { get; set; } = new List<NotificationChannel>();

    [InverseProperty(nameof(NotificationPreference.User))]
    public virtual ICollection<NotificationPreference> NotificationPreferences { get; set; } = new List<NotificationPreference>();

    [InverseProperty(nameof(Notification.User))]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    [InverseProperty(nameof(UsageCounter.User))]
    public virtual ICollection<UsageCounter> UsageCounters { get; set; } = new List<UsageCounter>();

    [InverseProperty(nameof(AuditLog.User))]
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
