using JP.DataAccess.Implementation;
using JP.DataAccess.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace JP.DataAccess;

/// <summary>
/// Dependency injection registration extensions for <c>JP.DataAccess</c>.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers SQL Server <see cref="ApplicationDbContext"/>, all module repositories, and <see cref="IUnitOfWork"/>.
    /// </summary>
    public static IServiceCollection AddJobPilotDataAccess(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString)
                   .UseSnakeCaseNamingConvention());

        return services.AddJobPilotRepositories();
    }

    /// <summary>
    /// Registers only the repository implementations and <see cref="IUnitOfWork"/>
    /// (useful when <see cref="ApplicationDbContext"/> is registered separately).
    /// </summary>
    public static IServiceCollection AddJobPilotRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        services.AddScoped<IUserSettingsRepository, UserSettingsRepository>();
        services.AddScoped<IProfileVaultRepository, ProfileVaultRepository>();
        services.AddScoped<IJobDiscoveryRepository, JobDiscoveryRepository>();
        services.AddScoped<IAutomationRuleRepository, AutomationRuleRepository>();
        services.AddScoped<IApplicationRepository, ApplicationRepository>();
        services.AddScoped<IInterviewReminderRepository, InterviewReminderRepository>();
        services.AddScoped<IEmailRepository, EmailRepository>();
        services.AddScoped<IFormEngineRepository, FormEngineRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IOperationsRepository, OperationsRepository>();
        services.AddScoped<IAnalyticsRepository, AnalyticsRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
