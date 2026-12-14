using JP.DataAccess.Interface.Models;
using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using JP.Facade.Interface;
using JP.Web.UI.Infrastructure;
using JP.Web.UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace JP.Web.UI.Controllers;

public sealed class InterviewsController : AuthorizedControllerBase
{
    private readonly IJobPilotFacade _facade;

    public InterviewsController(IJobPilotFacade facade)
    {
        _facade = facade;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var interviewsRes = await _facade.InterviewsAndReminders.GetUpcomingInterviewsAsync(CurrentUserId, cancellationToken: cancellationToken);
        var remindersRes = await _facade.InterviewsAndReminders.GetPendingRemindersAsync(CurrentUserId, cancellationToken);
        var appsRes = await _facade.Applications.GetTrackerAsync(CurrentUserId, new ApplicationTrackerFilter(PageSize: 50), cancellationToken);

        return View(new InterviewsIndexViewModel
        {
            UpcomingInterviews = interviewsRes.Value ?? [],
            PendingReminders = remindersRes.Value ?? [],
            RecentApplications = appsRes.Value?.Items ?? []
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ScheduleInterview(ScheduleInterviewFormModel form, CancellationToken cancellationToken)
    {
        var interview = new Interview
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            ApplicationId = form.ApplicationId,
            Kind = form.Kind,
            Status = form.Status,
            ScheduledAt = new DateTimeOffset(DateTime.SpecifyKind(form.ScheduledAtLocal, DateTimeKind.Utc)),
            Timezone = form.Timezone,
            DurationMinutes = form.DurationMinutes,
            JoinUrl = form.JoinUrl,
            PhoneNumber = form.PhoneNumber,
            Location = form.Location
        };

        var res = await _facade.InterviewsAndReminders.ScheduleInterviewAsync(interview, form.ScheduleCallReminders, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Interview scheduled.");
        else SetErrorToast(res);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateInterviewStatus(Guid id, InterviewStatus status, CancellationToken cancellationToken)
    {
        var res = await _facade.InterviewsAndReminders.UpdateInterviewStatusAsync(CurrentUserId, id, status, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Interview status updated.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ScheduleReminder(ScheduleReminderFormModel form, CancellationToken cancellationToken)
    {
        var reminder = new Reminder
        {
            Id = Guid.CreateVersion7(),
            UserId = CurrentUserId,
            ApplicationId = form.ApplicationId,
            Kind = form.Kind,
            DueAt = new DateTimeOffset(DateTime.SpecifyKind(form.DueAtLocal, DateTimeKind.Utc)),
            State = ReminderState.Pending,
            Payload = new ReminderPayload
            {
                Title = form.Title,
                Message = form.Message ?? form.Title
            }
        };

        var res = await _facade.InterviewsAndReminders.ScheduleReminderAsync(reminder, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Reminder scheduled.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelReminder(Guid id, CancellationToken cancellationToken)
    {
        var res = await _facade.InterviewsAndReminders.CancelReminderAsync(CurrentUserId, id, cancellationToken);
        if (res.IsSuccess) SetSuccessToast("Reminder cancelled.");
        else SetErrorToast(res);
        return RedirectToAction(nameof(Index));
    }
}
