using JP.Facade.Interface;

namespace JP.Facade.Implementation;

public sealed class JobPilotFacade : IJobPilotFacade
{
    public JobPilotFacade(
        IUserSettingsFacade userSettings,
        IProfileVaultFacade profileVault,
        IJobDiscoveryFacade jobDiscovery,
        IAutomationRuleFacade automationRules,
        IApplicationFacade applications,
        IInterviewReminderFacade interviewsAndReminders,
        IEmailIntegrationFacade emails,
        IFormEngineFacade formEngine,
        INotificationFacade notifications,
        IOperationsFacade operations,
        IAnalyticsFacade analytics)
    {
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

    public IUserSettingsFacade UserSettings { get; }
    public IProfileVaultFacade ProfileVault { get; }
    public IJobDiscoveryFacade JobDiscovery { get; }
    public IAutomationRuleFacade AutomationRules { get; }
    public IApplicationFacade Applications { get; }
    public IInterviewReminderFacade InterviewsAndReminders { get; }
    public IEmailIntegrationFacade Emails { get; }
    public IFormEngineFacade FormEngine { get; }
    public INotificationFacade Notifications { get; }
    public IOperationsFacade Operations { get; }
    public IAnalyticsFacade Analytics { get; }
}
