using JP.Facade.Implementation;
using JP.Facade.Interface;
using Microsoft.Extensions.DependencyInjection;

namespace JP.Facade;

public static class DependencyInjection
{
    public static IServiceCollection AddJobPilotFacades(this IServiceCollection services)
    {
        services.AddScoped<IUserSettingsFacade, UserSettingsFacade>();
        services.AddScoped<IProfileVaultFacade, ProfileVaultFacade>();
        services.AddScoped<IJobDiscoveryFacade, JobDiscoveryFacade>();
        services.AddScoped<IAutomationRuleFacade, AutomationRuleFacade>();
        services.AddScoped<IApplicationFacade, ApplicationFacade>();
        services.AddScoped<IInterviewReminderFacade, InterviewReminderFacade>();
        services.AddScoped<IEmailIntegrationFacade, EmailIntegrationFacade>();
        services.AddScoped<IFormEngineFacade, FormEngineFacade>();
        services.AddScoped<INotificationFacade, NotificationFacade>();
        services.AddScoped<IOperationsFacade, OperationsFacade>();
        services.AddScoped<IAnalyticsFacade, AnalyticsFacade>();

        services.AddScoped<IJobPilotFacade, JobPilotFacade>();

        return services;
    }
}
