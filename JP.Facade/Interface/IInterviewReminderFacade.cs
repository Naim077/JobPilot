using JP.Entities.Applications;
using JP.Entities.Enums;
using JP.Facade.Common;

namespace JP.Facade.Interface;

public interface IInterviewReminderFacade
{
    Task<FacadeResult<IReadOnlyList<Interview>>> GetUpcomingInterviewsAsync(Guid userId, DateTimeOffset? toUtc = null, CancellationToken cancellationToken = default);
    Task<FacadeResult<Interview>> ScheduleInterviewAsync(Interview interview, bool scheduleCallReminders = true, CancellationToken cancellationToken = default);
    Task<FacadeResult> UpdateInterviewStatusAsync(Guid userId, Guid interviewId, InterviewStatus status, CancellationToken cancellationToken = default);
    Task<FacadeResult> AttachCalendarEventAsync(Guid userId, Guid interviewId, string calendarEventId, CancellationToken cancellationToken = default);

    Task<FacadeResult<IReadOnlyList<Reminder>>> GetPendingRemindersAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<Reminder>> ScheduleReminderAsync(Reminder reminder, CancellationToken cancellationToken = default);
    Task<FacadeResult<IReadOnlyList<Reminder>>> ClaimDueRemindersAsync(int batchSize = 50, CancellationToken cancellationToken = default);
    Task<FacadeResult> MarkReminderFiredAsync(Guid reminderId, CancellationToken cancellationToken = default);
    Task<FacadeResult> CancelReminderAsync(Guid userId, Guid reminderId, CancellationToken cancellationToken = default);
}
