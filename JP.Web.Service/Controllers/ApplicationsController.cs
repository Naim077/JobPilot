using JP.DataAccess.Interface.Models;
using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.Facade.Interface;
using JP.Web.Service.Contracts;
using JP.Web.Service.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.Service.Controllers;

[Route("api/v1/applications")]
public sealed class ApplicationsController : ApiControllerBase
{
    private readonly IJobPilotFacade _facade;

    public ApplicationsController(IJobPilotFacade facade) => _facade = facade;

    [HttpGet]
    public async Task<ActionResult<PagedResult<Application>>> GetTracker(
        [FromQuery] ApplicationStatus[]? statuses,
        [FromQuery] ApplicationSubmissionMethod? method,
        [FromQuery] ApplicationSource? source,
        [FromQuery] Guid? companyId,
        [FromQuery] string? searchText,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        var filter = new ApplicationTrackerFilter(
            Statuses: statuses,
            CompanyId: companyId,
            Method: method,
            Source: source,
            SearchText: searchText,
            Page: page,
            PageSize: pageSize);
        return FromFacadeResult(await _facade.Applications.GetTrackerAsync(CurrentUserId, filter, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Application>> GetDetails(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Applications.GetDetailsAsync(CurrentUserId, id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<Application>> Create([FromBody] Application application, CancellationToken cancellationToken)
    {
        application.Id = application.Id == Guid.Empty ? Guid.CreateVersion7() : application.Id;
        application.UserId = CurrentUserId;
        return CreatedFromFacadeResult(await _facade.Applications.CreateApplicationAsync(application, cancellationToken), nameof(GetDetails), a => new { id = a.Id });
    }

    [HttpPost("{id:guid}/transition")]
    public async Task<IActionResult> TransitionStatus(Guid id, [FromBody] TransitionStatusRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Applications.TransitionStatusAsync(CurrentUserId, id, req.NewStatus, req.Actor, req.Note, req.AppliedAt, cancellationToken));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Applications.DeleteApplicationAsync(CurrentUserId, id, cancellationToken));

    [HttpGet("approval-queue")]
    public async Task<ActionResult<IReadOnlyList<ApplicationDraft>>> GetApprovalQueue(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Applications.GetApprovalQueueAsync(CurrentUserId, cancellationToken));

    [HttpPost("drafts")]
    public async Task<ActionResult<ApplicationDraft>> CreateDraft([FromBody] ApplicationDraft draft, CancellationToken cancellationToken)
    {
        draft.Id = draft.Id == Guid.Empty ? Guid.CreateVersion7() : draft.Id;
        draft.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.Applications.CreateDraftAsync(draft, cancellationToken));
    }

    [HttpPost("drafts/{draftId:guid}/approve")]
    public async Task<IActionResult> ApproveDraft(Guid draftId, [FromBody] ApproveDraftRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Applications.ApproveDraftAsync(CurrentUserId, draftId, req.AcknowledgeUnverifiedClaims, cancellationToken));

    [HttpPost("drafts/{draftId:guid}/reject")]
    public async Task<IActionResult> RejectDraft(Guid draftId, [FromBody] RejectDraftRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Applications.RejectDraftAsync(CurrentUserId, draftId, req.Reason, cancellationToken));

    [HttpPost("drafts/{draftId:guid}/sent")]
    public async Task<IActionResult> MarkDraftSent(Guid draftId, [FromBody] MarkDraftSentRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Applications.CompleteEmailSendAsync(CurrentUserId, draftId, req.ProviderMessageId ?? string.Empty, cancellationToken: cancellationToken));

    [HttpPost("drafts/{draftId:guid}/failed")]
    public async Task<IActionResult> MarkDraftFailed(Guid draftId, [FromBody] MarkDraftFailedRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Applications.FailEmailSendAsync(draftId, req.Error, cancellationToken));

    [HttpGet("companies/{companyId:guid}/contacts")]
    public async Task<ActionResult<IReadOnlyList<Contact>>> GetCompanyContacts(Guid companyId, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Applications.GetCompanyContactsAsync(CurrentUserId, companyId, cancellationToken));

    [HttpPost("contacts")]
    public async Task<ActionResult<Contact>> SaveContact([FromBody] Contact contact, CancellationToken cancellationToken)
    {
        contact.Id = contact.Id == Guid.Empty ? Guid.CreateVersion7() : contact.Id;
        contact.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.Applications.SaveContactAsync(contact, cancellationToken));
    }
}
