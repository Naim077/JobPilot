namespace JP.Facade.Interface;

/// <summary>
/// Unified entry point exposing all JobPilot business facades.
/// </summary>
public interface IJobPilotFacade
{
    IUserSettingsFacade UserSettings { get; }
    IProfileVaultFacade ProfileVault { get; }
    IJobDiscoveryFacade JobDiscovery { get; }
    IAutomationRuleFacade AutomationRules { get; }
    IApplicationFacade Applications { get; }
    IInterviewReminderFacade InterviewsAndReminders { get; }
    IEmailIntegrationFacade Emails { get; }
    IFormEngineFacade FormEngine { get; }
    INotificationFacade Notifications { get; }
    IOperationsFacade Operations { get; }
    IAnalyticsFacade Analytics { get; }
}
