using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.Facade.Interface;
using JP.Web.Service.Contracts;
using JP.Web.Service.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.Service.Controllers;

[Route("api/v1/interviews-reminders")]
public sealed class InterviewsRemindersController : ApiControllerBase
{
    private readonly IJobPilotFacade _facade;

    public InterviewsRemindersController(IJobPilotFacade facade) => _facade = facade;

    [HttpGet("interviews/upcoming")]
    public async Task<ActionResult<IReadOnlyList<Interview>>> GetUpcomingInterviews([FromQuery] DateTimeOffset? toUtc, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.InterviewsAndReminders.GetUpcomingInterviewsAsync(CurrentUserId, toUtc, cancellationToken));

    [HttpPost("interviews")]
    public async Task<ActionResult<Interview>> ScheduleInterview([FromBody] ScheduleInterviewRequest req, CancellationToken cancellationToken)
    {
        var interview = new Interview
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            ApplicationId = req.ApplicationId,
            Kind = req.Kind,
            Status = req.Status,
            ScheduledAt = req.ScheduledAt,
            Timezone = req.Timezone,
            DurationMinutes = req.DurationMinutes,
            JoinUrl = req.JoinUrl,
            PhoneNumber = req.PhoneNumber,
            Location = req.Location
        };

        return FromFacadeResult(await _facade.InterviewsAndReminders.ScheduleInterviewAsync(interview, req.ScheduleCallReminders, cancellationToken));
    }

    [HttpPut("interviews/{id:guid}/status")]
    public async Task<IActionResult> UpdateInterviewStatus(Guid id, [FromBody] UpdateInterviewStatusRequest req, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.InterviewsAndReminders.UpdateInterviewStatusAsync(CurrentUserId, id, req.Status, cancellationToken));

    [HttpGet("reminders/pending")]
    public async Task<ActionResult<IReadOnlyList<Reminder>>> GetPendingReminders(CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.InterviewsAndReminders.GetPendingRemindersAsync(CurrentUserId, cancellationToken));

    [HttpPost("reminders")]
    public async Task<ActionResult<Reminder>> ScheduleReminder([FromBody] ScheduleReminderRequest req, CancellationToken cancellationToken)
    {
        var reminder = new Reminder
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            ApplicationId = req.ApplicationId,
            InterviewId = req.InterviewId,
            Kind = req.Kind,
            DueAt = req.DueAt,
            State = ReminderState.Pending,
            Payload = req.Payload
        };

        return FromFacadeResult(await _facade.InterviewsAndReminders.ScheduleReminderAsync(reminder, cancellationToken));
    }

    [HttpDelete("reminders/{id:guid}")]
    public async Task<IActionResult> CancelReminder(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.InterviewsAndReminders.CancelReminderAsync(CurrentUserId, id, cancellationToken));

    [HttpPost("reminders/{id:guid}/fired")]
    public async Task<IActionResult> MarkReminderFired(Guid id, CancellationToken cancellationToken)
        => FromFacadeResult(await _facade.InterviewsAndReminders.MarkReminderFiredAsync(id, cancellationToken));
}
