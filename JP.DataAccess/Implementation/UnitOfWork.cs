using JP.DataAccess.Interface;
using Microsoft.EntityFrameworkCore.Storage;

namespace JP.DataAccess.Implementation;

/// <summary>
/// Coordinates atomic persistence and explicit PostgreSQL transactions across all JobPilot repositories.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _currentTransaction;

    public UnitOfWork(
        ApplicationDbContext context,
        IUserSettingsRepository userSettings,
        IProfileVaultRepository profileVault,
        IJobDiscoveryRepository jobDiscovery,
        IAutomationRuleRepository automationRules,
        IApplicationRepository applications,
        IInterviewReminderRepository interviewsAndReminders,
        IEmailRepository emails,
        IFormEngineRepository formEngine,
        INotificationRepository notifications,
        IOperationsRepository operations,
        IAnalyticsRepository analytics)
    {
        _context = context;
        UserSettings = userSettings;
        ProfileVault = profileVault;
        JobDiscovery = jobDiscovery;
        AutomationRules = automationRules;
        Applications = applications;
        InterviewsAndReminders = interviewsAndReminders;
        Emails = emails;
        FormEngine = formEngine;
        Notifications = notifications;
        Operations = operations;
        Analytics = analytics;
    }

    public IUserSettingsRepository UserSettings { get; }
    public IProfileVaultRepository ProfileVault { get; }
    public IJobDiscoveryRepository JobDiscovery { get; }
    public IAutomationRuleRepository AutomationRules { get; }
    public IApplicationRepository Applications { get; }
    public IInterviewReminderRepository InterviewsAndReminders { get; }
    public IEmailRepository Emails { get; }
    public IFormEngineRepository FormEngine { get; }
    public INotificationRepository Notifications { get; }
    public IOperationsRepository Operations { get; }
    public IAnalyticsRepository Analytics { get; }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is not null)
        {
            return;
        }

        _currentTransaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is null)
        {
            return;
        }

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            await _currentTransaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            if (_currentTransaction is not null)
            {
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is null)
        {
            return;
        }

        try
        {
            await _currentTransaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_currentTransaction is not null)
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }
}
