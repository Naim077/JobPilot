using System.ComponentModel.DataAnnotations;
using JP.Entities.Automation;
using JP.Entities.Enums;
using JP.Entities.Profiles;

namespace JP.Web.UI.Models;

public sealed class AutomationRulesIndexViewModel
{
    public IReadOnlyList<AutomationRule> Rules { get; set; } = [];
    public IReadOnlyList<Document> CvDocuments { get; set; } = [];
    public bool IsAutomationPaused { get; set; }
}

public sealed class AutomationRuleFormModel
{
    public Guid? Id { get; set; }
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public AutomationMode Mode { get; set; } = AutomationMode.Review;
    [Range(0, 100)]
    public short? MinMatchScore { get; set; }
    public string AllowedMethodsCsv { get; set; } = "email, web_form";
    [Range(1, 200)]
    public int? DailyCap { get; set; }
    public Guid? DefaultCvDocumentId { get; set; }
    [StringLength(100)]
    public string? TemplateKey { get; set; }
}
