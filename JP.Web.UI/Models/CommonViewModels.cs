namespace JP.Web.UI.Models;

public sealed class TopBarStatusViewModel
{
    public string DisplayName { get; set; } = "User";
    public bool IsAutomationPaused { get; set; }
    public int UnreadNotifications { get; set; }
    public int PendingApprovals { get; set; }
}

public sealed class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
