using JP.DataAccess.Interface;
using JP.Entities.Applications;
using JP.Entities.Automation;
using JP.Entities.Discovery;
using JP.Entities.Email;
using JP.Entities.Forms;
using JP.Entities.Identity;
using JP.Entities.Notifications;
using JP.Entities.Operations;
using JP.Entities.Profiles;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JP.DataAccess;

/// <summary>
/// Primary EF Core 10 DbContext for JobPilot on Microsoft SQL Server.
/// Inherits from <see cref="IdentityDbContext{TUser, TRole, TKey}"/> with UUIDv7 keys,
/// applies all 35 <see cref="IEntityTypeConfiguration{TEntity}"/> definitions, and enforces tenant isolation
/// via global query filters backed by <see cref="ICurrentUser"/>.
/// </summary>
public sealed class ApplicationDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    private readonly ICurrentUser _currentUser;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ICurrentUser? currentUser = null)
        : base(options)
    {
        _currentUser = currentUser ?? NullCurrentUser.Instance;
    }

    // Module A: Identity and Settings
    public DbSet<UserSettings> UserSettings => Set<UserSettings>();

    // Module B: Profile and Vault
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<ProfileEducation> ProfileEducations => Set<ProfileEducation>();
    public DbSet<ProfileExperience> ProfileExperiences => Set<ProfileExperience>();
    public DbSet<ProfileProject> ProfileProjects => Set<ProfileProject>();
    public DbSet<ProfileSkill> ProfileSkills => Set<ProfileSkill>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<AnswerBankItem> AnswerBankItems => Set<AnswerBankItem>();

    // Module C: Discovery
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<JobSource> JobSources => Set<JobSource>();
    public DbSet<SearchProfile> SearchProfiles => Set<SearchProfile>();
    public DbSet<JobPosting> JobPostings => Set<JobPosting>();
    public DbSet<CompanyBlocklistEntry> CompanyBlocklist => Set<CompanyBlocklistEntry>();

    // Module D: Automation
    public DbSet<AutomationRule> AutomationRules => Set<AutomationRule>();

    // Module E: Applications and Tracking
    public DbSet<Application> Applications => Set<Application>();
    public DbSet<ApplicationDraft> ApplicationDrafts => Set<ApplicationDraft>();
    public DbSet<ApplicationEvent> ApplicationEvents => Set<ApplicationEvent>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<Interview> Interviews => Set<Interview>();
    public DbSet<Reminder> Reminders => Set<Reminder>();

    // Module F: Email Integration
    public DbSet<ConnectedAccount> ConnectedAccounts => Set<ConnectedAccount>();
    public DbSet<EmailThread> EmailThreads => Set<EmailThread>();
    public DbSet<EmailMessage> EmailMessages => Set<EmailMessage>();
    public DbSet<EmailMatchCandidate> EmailMatchCandidates => Set<EmailMatchCandidate>();
    public DbSet<ImportJob> ImportJobs => Set<ImportJob>();

    // Module G: Form Engine
    public DbSet<FormRun> FormRuns => Set<FormRun>();
    public DbSet<FormRunStep> FormRunSteps => Set<FormRunStep>();
    public DbSet<FormTemplate> FormTemplates => Set<FormTemplate>();

    // Module H: Notifications
    public DbSet<NotificationChannel> NotificationChannels => Set<NotificationChannel>();
    public DbSet<NotificationPreference> NotificationPreferences => Set<NotificationPreference>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationDelivery> NotificationDeliveries => Set<NotificationDelivery>();

    // Module I: Operations
    public DbSet<UsageCounter> UsageCounters => Set<UsageCounter>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSnakeCaseNamingConvention();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Apply all 35 IEntityTypeConfiguration<T> classes in this assembly
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Apply tenant global query filters (scoped ICurrentUser service)
        ApplyTenantQueryFilters(builder);
    }

    private void ApplyTenantQueryFilters(ModelBuilder builder)
    {
        // Module A & B
        builder.Entity<UserSettings>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<Profile>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<ProfileEducation>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<ProfileExperience>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<ProfileProject>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<ProfileSkill>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<Document>().HasQueryFilter(x => x.UserId == _currentUser.UserId && x.DeletedAt == null);
        builder.Entity<AnswerBankItem>().HasQueryFilter(x => x.UserId == _currentUser.UserId);

        // Module C (companies is global; job_sources allows platform-wide UserId == null)
        builder.Entity<JobSource>().HasQueryFilter(x => x.UserId == null || x.UserId == _currentUser.UserId);
        builder.Entity<SearchProfile>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<JobPosting>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<CompanyBlocklistEntry>().HasQueryFilter(x => x.UserId == _currentUser.UserId);

        // Module D
        builder.Entity<AutomationRule>().HasQueryFilter(x => x.UserId == _currentUser.UserId);

        // Module E
        builder.Entity<Application>().HasQueryFilter(x => x.UserId == _currentUser.UserId && x.DeletedAt == null);
        builder.Entity<ApplicationDraft>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<ApplicationEvent>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<Contact>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<Interview>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<Reminder>().HasQueryFilter(x => x.UserId == _currentUser.UserId);

        // Module F
        builder.Entity<ConnectedAccount>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<EmailThread>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<EmailMessage>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<EmailMatchCandidate>().HasQueryFilter(x => x.Message.UserId == _currentUser.UserId);
        builder.Entity<ImportJob>().HasQueryFilter(x => x.UserId == _currentUser.UserId);

        // Module G (form_templates is platform-wide)
        builder.Entity<FormRun>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<FormRunStep>().HasQueryFilter(x => x.FormRun.UserId == _currentUser.UserId);

        // Module H
        builder.Entity<NotificationChannel>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<NotificationPreference>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<Notification>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<NotificationDelivery>().HasQueryFilter(x => x.Notification.UserId == _currentUser.UserId);

        // Module I
        builder.Entity<UsageCounter>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
        builder.Entity<AuditLog>().HasQueryFilter(x => x.UserId == _currentUser.UserId);
    }

    private sealed class NullCurrentUser : ICurrentUser
    {
        public static readonly NullCurrentUser Instance = new();
        public Guid? UserId => null;
        public bool IsAuthenticated => false;
    }
}
