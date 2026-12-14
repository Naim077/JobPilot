using JP.DataAccess.Interface.Models;
using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.Facade.Interface;
using JP.Web.UI.Infrastructure;
using JP.Web.UI.Models;
using JP.Web.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.UI.Controllers;

public sealed class ApplicationsController : AuthorizedControllerBase
{
    private readonly IJobPilotFacade _facade;

    public ApplicationsController(IJobPilotFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        ApplicationStatus? status,
        ApplicationSubmissionMethod? method,
        ApplicationSource? source,
        string? searchText,
        string viewMode = "table",
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var filter = new ApplicationTrackerFilter(
            Statuses: status.HasValue ? [status.Value] : null,
            Method: method,
            Source: source,
            SearchText: searchText,
            Page: page,
            PageSize: viewMode == "kanban" ? 100 : 25);

        var appsRes = await _facade.Applications.GetTrackerAsync(CurrentUserId, filter, cancellationToken);
        var cvsRes = await _facade.ProfileVault.GetDocumentsAsync(CurrentUserId, DocumentKind.Cv, cancellationToken);

        return View(new ApplicationTrackerViewModel
        {
            Applications = appsRes.Value ?? new([], 0, page, 25),
            CvDocuments = cvsRes.Value ?? [],
            Status = status,
            Method = method,
            Source = source,
            SearchText = searchText,
            ViewMode = viewMode
        });
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        var appRes = await _facade.Applications.GetDetailsAsync(CurrentUserId, id, cancellationToken);
        if (appRes.IsFailure || appRes.Value is null)
        {
            SetErrorToast(appRes);
            return RedirectToAction(nameof(Index));
        }

        var contactsRes = await _facade.Applications.GetCompanyContactsAsync(CurrentUserId, appRes.Value.CompanyId, cancellationToken);
        var docsRes = await _facade.ProfileVault.GetDocumentsAsync(CurrentUserId, cancellationToken: cancellationToken);

        return View(new ApplicationDetailsViewModel
        {
            Application = appRes.Value,
            CompanyContacts = contactsRes.Value ?? [],
            VaultDocuments = docsRes.Value ?? []
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateApplicationFormModel form, CancellationToken cancellationToken)
    {
        var companyRes = await _facade.JobDiscovery.ResolveOrCreateCompanyAsync(form.CompanyName, form.CompanyDomain, cancellationToken: cancellationToken);
        if (companyRes.IsFailure || companyRes.Value is null)
        {
            SetErrorToast(companyRes);
            return RedirectToAction(nameof(Index));
        }

        var app = new Application
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            CompanyId = companyRes.Value.Id,
            PostingId = form.PostingId,
            RoleTitle = form.RoleTitle,
            Method = form.Method,
            Status = form.Status,
            Source = ApplicationSource.System,
            ModeUsed = ApplicationModeUsed.Review,
            CvDocumentId = form.CvDocumentId,
            Notes = form.Notes,
            AppliedAt = form.Status == ApplicationStatus.Applied ? DateTimeOffset.UtcNow : null
        };

        var res = await _facade.Applications.CreateApplicationAsync(app, cancellationToken);
        if (res.IsSuccess && res.Value is not null)
        {
            SetSuccessToast($"Application for '{app.RoleTitle}' created.");
            return RedirectToAction(nameof(Details), new { id = res.Value.Id });
        }

        SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFromPosting(Guid postingId, CancellationToken cancellationToken)
    {
        var postingRes = await _facade.JobDiscovery.GetPostingAsync(CurrentUserId, postingId, cancellationToken);
        if (postingRes.IsFailure || postingRes.Value is null)
        {
            SetErrorToast(postingRes);
            return RedirectToAction("Index", "JobDiscovery");
        }

        var p = postingRes.Value;
        var method = p.ApplicationMethod switch
        {
            JobApplicationMethod.Email => ApplicationSubmissionMethod.Email,
            JobApplicationMethod.WebForm => ApplicationSubmissionMethod.WebForm,
            JobApplicationMethod.ExternalPortal => ApplicationSubmissionMethod.ExternalPortal,
            _ => ApplicationSubmissionMethod.Manual
        };

        var app = new Application
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            PostingId = p.Id,
            CompanyId = p.CompanyId,
            RoleTitle = p.Title,
            Method = method,
            Status = ApplicationStatus.Draft,
            Source = ApplicationSource.System,
            ModeUsed = ApplicationModeUsed.Review
        };

        var res = await _facade.Applications.CreateApplicationAsync(app, cancellationToken);
        if (res.IsSuccess && res.Value is not null)
        {
            SetSuccessToast("Application workspace initialized from posting.");
            return RedirectToAction(nameof(Details), new { id = res.Value.Id });
        }

        SetErrorToast(res);
        return RedirectToAction("Index", "JobDiscovery");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TransitionStatus(Guid id, ApplicationStatus newStatus, string? note, CancellationToken cancellationToken)
    {
        var appliedAt = newStatus == ApplicationStatus.Applied ? DateTimeOffset.UtcNow : (DateTimeOffset?)null;
        var res = await _facade.Applications.TransitionStatusAsync(CurrentUserId, id, newStatus, EventActor.User, note, appliedAt, cancellationToken);
        if (res.IsSuccess) SetSuccessToast($"Status updated to {UiFormatters.HumanizeEnum(newStatus)}.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var res = await _facade.Applications.DeleteApplicationAsync(CurrentUserId, id, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Application archived.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ApprovalQueue(CancellationToken cancellationToken)
    {
        var res = await _facade.Applications.GetApprovalQueueAsync(CurrentUserId, cancellationToken);
        return View(res.Value ?? []);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDraft(CreateDraftFormModel form, CancellationToken cancellationToken)
    {
        var draft = new ApplicationDraft
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            ApplicationId = form.ApplicationId,
            Kind = form.Kind,
            ToAddresses = UiFormatters.SplitCsv(form.ToAddressesCsv),
            Subject = form.Subject,
            Body = form.Body,
            AttachmentDocumentIds = form.AttachmentDocumentIds,
            Status = form.Status
        };

        var res = await _facade.Applications.CreateDraftAsync(draft, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Application draft saved.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Details), new { id = form.ApplicationId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveDraft(Guid draftId, bool acknowledgeUnverifiedClaims = false, string? returnUrl = null, CancellationToken cancellationToken = default)
    {
        var res = await _facade.Applications.ApproveDraftAsync(CurrentUserId, draftId, acknowledgeUnverifiedClaims, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Draft approved for sending.");
        else SetErrorToast(res);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction(nameof(ApprovalQueue));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectDraft(Guid draftId, string? reason, string? returnUrl = null, CancellationToken cancellationToken = default)
    {
        var res = await _facade.Applications.RejectDraftAsync(CurrentUserId, draftId, reason, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Draft rejected.");
        else SetErrorToast(res);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction(nameof(ApprovalQueue));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveContact(SaveContactFormModel form, CancellationToken cancellationToken)
    {
        var contact = new Contact
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            CompanyId = form.CompanyId,
            Name = form.Name,
            Email = form.Email,
            Phone = form.Phone,
            JobTitle = form.JobTitle,
            Source = ContactSource.Manual
        };

        var res = await _facade.Applications.SaveContactAsync(contact, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("HR contact saved.");
        else SetErrorToast(res);

        if (form.ReturnApplicationId.HasValue)
            return RedirectToAction(nameof(Details), new { id = form.ReturnApplicationId.Value });
        return RedirectToAction(nameof(Index));
    }
}
