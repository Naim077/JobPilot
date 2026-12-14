using JP.Entities.Forms;
using JP.Facade.Interface;
using JP.Web.Service.Contracts;
using JP.Web.Service.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.Service.Controllers;

[Route("api/v1/form-engine")]
public sealed class FormEngineController : ApiControllerBase
{
    private readonly IJobPilotFacade _facade;

    public FormEngineController(IJobPilotFacade facade) => _facade = facade;

    [HttpPost("runs")]
    public async Task<ActionResult<FormRun>> QueueFormRun([FromBody] QueueFormRunRequest req, CancellationToken cancellationToken)
        => CreatedFromFacadeResult(
            await _facade.FormEngine.QueueFormRunAsync(CurrentUserId, req.ApplicationId, req.Url, CurrentLocalDay, req.DailyFormCap, cancellationToken),
            nameof(GetFormRun),
            r => new { formRunId = r.Id });

    [HttpGet("runs/{formRunId:guid}")]
    public async Task<ActionResult<FormRun>> GetFormRun(Guid formRunId, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.FormEngine.GetFormRunAsync(CurrentUserId, formRunId, cancellationToken));

    [HttpPost("runs/steps")]
    public async Task<IActionResult> RecordStepProgress([FromBody] FormRunStep step, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.FormEngine.RecordStepProgressAsync(step, cancellationToken));

    [HttpPost("runs/{formRunId:guid}/pause")]
    public async Task<IActionResult> PauseForUserAction(Guid formRunId, [FromBody] PauseFormRunRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.FormEngine.PauseForUserActionAsync(CurrentUserId, formRunId, req.Reason, req.Detail, cancellationToken));

    [HttpPost("runs/{formRunId:guid}/complete")]
    public async Task<IActionResult> CompleteSubmission(Guid formRunId, [FromBody] CompleteFormRunRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.FormEngine.CompleteSubmissionAsync(CurrentUserId, formRunId, req.ConfirmationStorageKey, req.ConfirmationText, cancellationToken));

    [HttpPost("runs/{formRunId:guid}/fail")]
    public async Task<IActionResult> FailFormRun(Guid formRunId, [FromBody] FailFormRunRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.FormEngine.FailFormRunAsync(CurrentUserId, formRunId, req.ErrorCode, req.ErrorDetail, cancellationToken));

    [HttpPost("templates")]
    public async Task<ActionResult<FormTemplate>> SaveTemplate([FromBody] FormTemplate template, CancellationToken cancellationToken)
    {
        template.Id = template.Id == Guid.Empty ? Guid.CreateVersion7() : template.Id;
        return FromFacadeResult(await _facade.FormEngine.SaveTemplateAsync(template, cancellationToken));
    }

    [HttpPost("maintenance/purge-artifacts")]
    public async Task<ActionResult<IReadOnlyList<string>>> PurgeOldArtifacts([FromQuery] int retentionDays = 30, CancellationToken cancellationToken = default)
        => FromFacadeResult(await _facade.FormEngine.PurgeOldRunArtifactsAsync(retentionDays, cancellationToken));
}
