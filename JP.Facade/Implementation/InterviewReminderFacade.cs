using JP.DataAccess.Interface;
using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;
using JP.Facade.Common;
using JP.Facade.Interface;

namespace JP.Facade.Implementation;

public sealed class InterviewReminderFacade : IInterviewReminderFacade
{
    private readonly IUnitOfWork _uow;

    public InterviewReminderFacade(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<FacadeResult<IReadOnlyList<Interview>>> GetUpcomingInterviewsAsync(
        Guid userId,
        DateTimeOffset? toUtc = null,
        CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<Interview>>.Success(
            await _uow.InterviewsAndReminders.GetUpcomingInterviewsAsync(userId, DateTimeOffset.UtcNow, toUtc, cancellationToken));

    public async Task<FacadeResult<Interview>> ScheduleInterviewAsync(
        Interview interview,
        bool scheduleCallReminders = true,
        CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(interview.UserId, nameof(interview.UserId))
            .NotEmpty(interview.ApplicationId, nameof(interview.ApplicationId))
            .Required(interview.Timezone, nameof(interview.Timezone), 100)
            .ValidHttpUrl(interview.JoinUrl, nameof(interview.JoinUrl))
            .MaxLength(interview.PhoneNumber, nameof(interview.PhoneNumber), 50)
            .MaxLength(interview.Location, nameof(interview.Location), 500);

        if (interview.DurationMinutes is <= 0 or > 1440)
            v.AddError(nameof(interview.DurationMinutes), "DurationMinutes must be between 1 and 1440 minutes.");

        if (v.HasErrors)
            return v.ToResult(interview);

        var app = await _uow.Applications.GetDetailsAsync(interview.UserId, interview.ApplicationId, cancellationToken);
        if (app is null)
            return FacadeResult<Interview>.Failure(FacadeErrorCode.NotFound, "Application was not found.");

        var now = DateTimeOffset.UtcNow;

        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            await _uow.InterviewsAndReminders.AddInterviewAsync(interview, cancellationToken);

            if (app.Status is ApplicationStatus.Applied or ApplicationStatus.Acknowledged or ApplicationStatus.UnderReview)
            {
                await _uow.Applications.TransitionStatusAsync(
                    interview.UserId,
                    interview.ApplicationId,
                    ApplicationStatus.InterviewScheduled,
                    EventActor.System,
                    "interview.scheduled",
                    new ApplicationEventPayload { InterviewId = interview.Id },
                    cancellationToken: cancellationToken);
            }

            if (scheduleCallReminders && interview.ScheduledAt > now)
            {
                var reminders = new List<Reminder>();
                var t30 = interview.ScheduledAt.AddMinutes(-30);
                var t5 = interview.ScheduledAt.AddMinutes(-5);

                if (t30 > now)
                {
                    reminders.Add(new Reminder
                    {
                        UserId = interview.UserId,
                        ApplicationId = interview.ApplicationId,
                        InterviewId = interview.Id,
                        Kind = ReminderKind.Interview30m,
                        DueAt = t30,
                        State = ReminderState.Pending,
                        Payload = new ReminderPayload
                        {
                            Title = $"Interview in 30 minutes: {app.RoleTitle}",
                            Message = $"Upcoming {interview.Kind} interview with {app.Company.Name}."
                        }
                    });
                }

                if (t5 > now)
                {
                    reminders.Add(new Reminder
                    {
                        UserId = interview.UserId,
                        ApplicationId = interview.ApplicationId,
                        InterviewId = interview.Id,
                        Kind = ReminderKind.Interview5m,
                        DueAt = t5,
                        State = ReminderState.Pending,
                        Payload = new ReminderPayload
                        {
                            Title = $"Interview in 5 minutes: {app.RoleTitle}",
                            Message = $"Starting shortly with {app.Company.Name}."
                        }
                    });
                }

                if (reminders.Count > 0)
                    await _uow.InterviewsAndReminders.AddRemindersAsync(reminders, cancellationToken);
            }

            await _uow.CommitTransactionAsync(cancellationToken);
            return FacadeResult<Interview>.Success(interview);
        }
        catch
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<FacadeResult> UpdateInterviewStatusAsync(
        Guid userId,
        Guid interviewId,
        InterviewStatus status,
        CancellationToken cancellationToken = default)
    {
        var interview = await _uow.InterviewsAndReminders.GetInterviewByIdAsync(userId, interviewId, cancellationToken);
        if (interview is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Interview was not found.");

        await _uow.InterviewsAndReminders.UpdateInterviewStatusAsync(userId, interviewId, status, cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> AttachCalendarEventAsync(
        Guid userId,
        Guid interviewId,
        string calendarEventId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(calendarEventId))
            return FacadeResult.Failure(FacadeErrorCode.ValidationFailed, "CalendarEventId is required.");

        var interview = await _uow.InterviewsAndReminders.GetInterviewByIdAsync(userId, interviewId, cancellationToken);
        if (interview is null)
            return FacadeResult.Failure(FacadeErrorCode.NotFound, "Interview was not found.");

        await _uow.InterviewsAndReminders.SetCalendarEventIdAsync(userId, interviewId, calendarEventId.Trim(), cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<IReadOnlyList<Reminder>>> GetPendingRemindersAsync(Guid userId, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<Reminder>>.Success(await _uow.InterviewsAndReminders.GetPendingRemindersForUserAsync(userId, cancellationToken));

    public async Task<FacadeResult<Reminder>> ScheduleReminderAsync(Reminder reminder, CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .NotEmpty(reminder.UserId, nameof(reminder.UserId));

        if (reminder.DueAt <= DateTimeOffset.UtcNow)
            v.AddError(nameof(reminder.DueAt), "Reminder DueAt must be in the future.");

        if (v.HasErrors)
            return v.ToResult(reminder);

        if (reminder.ApplicationId.HasValue)
        {
            var app = await _uow.Applications.GetDetailsAsync(reminder.UserId, reminder.ApplicationId.Value, cancellationToken);
            if (app is null)
                return FacadeResult<Reminder>.Failure(FacadeErrorCode.NotFound, "Referenced application was not found.");
        }

        await _uow.InterviewsAndReminders.AddReminderAsync(reminder, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult<Reminder>.Success(reminder);
    }

    public async Task<FacadeResult<IReadOnlyList<Reminder>>> ClaimDueRemindersAsync(int batchSize = 50, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<Reminder>>.Success(
            await _uow.InterviewsAndReminders.ClaimDueRemindersAsync(DateTimeOffset.UtcNow, batchSize, cancellationToken));

    public async Task<FacadeResult> MarkReminderFiredAsync(Guid reminderId, CancellationToken cancellationToken = default)
    {
        await _uow.InterviewsAndReminders.MarkReminderFiredAsync(reminderId, DateTimeOffset.UtcNow, cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> CancelReminderAsync(Guid userId, Guid reminderId, CancellationToken cancellationToken = default)
    {
        await _uow.InterviewsAndReminders.CancelReminderAsync(userId, reminderId, cancellationToken);
        return FacadeResult.Success();
    }
}
