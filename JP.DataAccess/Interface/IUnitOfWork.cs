namespace JP.DataAccess.Interface;

/// <summary>
/// Coordinates atomic database persistence and explicit PostgreSQL transactions across all JobPilot repositories.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    IUserSettingsRepository UserSettings { get; }
    IProfileVaultRepository ProfileVault { get; }
    IJobDiscoveryRepository JobDiscovery { get; }
    IAutomationRuleRepository AutomationRules { get; }
    IApplicationRepository Applications { get; }
    IInterviewReminderRepository InterviewsAndReminders { get; }
    IEmailRepository Emails { get; }
    IFormEngineRepository FormEngine { get; }
    INotificationRepository Notifications { get; }
    IOperationsRepository Operations { get; }
    IAnalyticsRepository Analytics { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
