using System.ComponentModel.DataAnnotations;
using JP.DataAccess.Interface.Models;
using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.Entities.Profiles;

namespace JP.Web.UI.Models;

public sealed class ApplicationTrackerViewModel
{
    public PagedResult<Application> Applications { get; set; } = new([], 0, 1, 25);
    public IReadOnlyList<Document> CvDocuments { get; set; } = [];
    public ApplicationStatus? Status { get; set; }
    public ApplicationSubmissionMethod? Method { get; set; }
    public ApplicationSource? Source { get; set; }
    public string? SearchText { get; set; }
    public string ViewMode { get; set; } = "table";
}

public sealed class ApplicationDetailsViewModel
{
    public Application Application { get; set; } = null!;
    public IReadOnlyList<Contact> CompanyContacts { get; set; } = [];
    public IReadOnlyList<Document> VaultDocuments { get; set; } = [];
}

public sealed class CreateApplicationFormModel
{
    [Required, StringLength(250)]
    public string CompanyName { get; set; } = string.Empty;
    [StringLength(255)]
    public string? CompanyDomain { get; set; }
    [Required, StringLength(300)]
    public string RoleTitle { get; set; } = string.Empty;
    public ApplicationSubmissionMethod Method { get; set; } = ApplicationSubmissionMethod.Email;
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Draft;
    public Guid? PostingId { get; set; }
    public Guid? CvDocumentId { get; set; }
    public string? Notes { get; set; }
}

public sealed class CreateDraftFormModel
{
    [Required]
    public Guid ApplicationId { get; set; }
    public DraftKind Kind { get; set; } = DraftKind.Email;
    [Required]
    public string ToAddressesCsv { get; set; } = string.Empty;
    [StringLength(500)]
    public string? Subject { get; set; }
    [Required]
    public string Body { get; set; } = string.Empty;
    public List<Guid> AttachmentDocumentIds { get; set; } = [];
    public DraftStatus Status { get; set; } = DraftStatus.NeedsApproval;
}

public sealed class SaveContactFormModel
{
    [Required]
    public Guid CompanyId { get; set; }
    public Guid? ReturnApplicationId { get; set; }
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;
    [EmailAddress]
    public string? Email { get; set; }
    [StringLength(50)]
    public string? Phone { get; set; }
    [StringLength(200)]
    public string? JobTitle { get; set; }
}
