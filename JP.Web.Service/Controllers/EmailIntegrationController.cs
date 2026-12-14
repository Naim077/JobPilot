using JP.Entities.Email;
using JP.Facade.Interface;
using JP.Web.Service.Contracts;
using JP.Web.Service.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.Service.Controllers;

[Route("api/v1/emails")]
public sealed class EmailIntegrationController : ApiControllerBase
{
    private readonly IJobPilotFacade _facade;

    public EmailIntegrationController(IJobPilotFacade facade) => _facade = facade;

    [HttpGet("accounts")]
    public async Task<ActionResult<IReadOnlyList<ConnectedAccount>>> GetConnectedAccounts(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Emails.GetConnectedAccountsAsync(CurrentUserId, cancellationToken));

    [HttpPost("accounts")]
    public async Task<ActionResult<ConnectedAccount>> ConnectAccount([FromBody] ConnectedAccount account, CancellationToken cancellationToken)
    {
        account.Id = account.Id == Guid.Empty ? Guid.CreateVersion7() : account.Id;
        account.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.Emails.ConnectAccountAsync(account, cancellationToken));
    }

    [HttpDelete("accounts/{accountId:guid}")]
    public async Task<IActionResult> RevokeAccount(Guid accountId, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Emails.RevokeAccountAsync(CurrentUserId, accountId, cancellationToken));

    [HttpPost("messages/ingest")]
    public async Task<ActionResult<EmailMessage>> IngestMessage([FromBody] IngestMessageRequest req, CancellationToken cancellationToken)
    {
        var thread = new EmailThread
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            ConnectedAccountId = req.ConnectedAccountId,
            ProviderThreadId = req.ProviderThreadId,
            Subject = req.Subject
        };

        var message = new EmailMessage
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            ConnectedAccountId = req.ConnectedAccountId,
            ProviderMessageId = req.ProviderMessageId,
            Direction = req.Direction,
            FromAddress = req.FromAddress,
            ToAddresses = req.ToAddresses ?? [],
            Subject = req.Subject,
            Snippet = req.Snippet,
            ReceivedAt = req.ReceivedAt ?? DateTimeOffset.UtcNow
        };

        return FromFacadeResult(await _facade.Emails.IngestMessageAsync(thread, message, cancellationToken));
    }

    [HttpPut("messages/{messageId:guid}/classification")]
    public async Task<IActionResult> ApplyClassification(Guid messageId, [FromBody] ApplyClassificationRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Emails.ApplyClassificationAsync(messageId, req.Classification, req.Confidence, req.Extracted, cancellationToken));

    [HttpGet("messages/review")]
    public async Task<ActionResult<IReadOnlyList<EmailMessage>>> GetMessagesNeedingReview([FromQuery] int limit = 50, CancellationToken cancellationToken = default)
        => FromFacadeResult(await _facade.Emails.GetMessagesNeedingReviewAsync(CurrentUserId, limit, cancellationToken));

    [HttpPost("messages/{messageId:guid}/confirm-match")]
    public async Task<IActionResult> ConfirmMatch(Guid messageId, [FromBody] ConfirmMessageMatchRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Emails.ConfirmMessageApplicationMatchAsync(CurrentUserId, messageId, req.ApplicationId, cancellationToken));

    [HttpPost("imports")]
    public async Task<ActionResult<ImportJob>> StartImport([FromBody] ImportJob importJob, CancellationToken cancellationToken)
    {
        importJob.Id = importJob.Id == Guid.Empty ? Guid.CreateVersion7() : importJob.Id;
        importJob.UserId = CurrentUserId;
        return FromFacadeResult(await _facade.Emails.StartMailboxImportAsync(importJob, cancellationToken));
    }

    [HttpPost("maintenance/purge-snippets")]
    public async Task<ActionResult<int>> PurgeExpiredSnippets(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.Emails.PurgeExpiredSnippetsAsync(cancellationToken));
}
