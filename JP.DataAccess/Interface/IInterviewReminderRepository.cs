using JP.Entities.Applications;
using JP.Entities.Enums;

namespace JP.DataAccess.Interface;

/// <summary>
/// Module E (Scheduling): Manages interviews, calendar sync metadata, and background-worker reminders (FR-6.6, FR-8.5, FR-8.8).
/// </summary>
public interface IInterviewReminderRepository
{
    // Interviews
    Task<Interview?> GetInterviewByIdAsync(Guid userId, Guid interviewId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Interview>> GetInterviewsByApplicationAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Uses partial index on (user_id, scheduled_at) WHERE status IN ('proposed', 'confirmed').
    /// </summary>
    Task<IReadOnlyList<Interview>> GetUpcomingInterviewsAsync(
        Guid userId,
        DateTimeOffset fromUtc,
        DateTimeOffset? toUtc = null,
        CancellationToken cancellationToken = default);

    Task AddInterviewAsync(Interview interview, CancellationToken cancellationToken = default);
    void UpdateInterview(Interview interview);
    Task UpdateInterviewStatusAsync(Guid userId, Guid interviewId, InterviewStatus status, CancellationToken cancellationToken = default);
    Task SetCalendarEventIdAsync(Guid userId, Guid interviewId, string calendarEventId, CancellationToken cancellationToken = default);

    // Reminders
    Task<IReadOnlyList<Reminder>> GetPendingRemindersForUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task AddReminderAsync(Reminder reminder, CancellationToken cancellationToken = default);
    Task AddRemindersAsync(IEnumerable<Reminder> reminders, CancellationToken cancellationToken = default);

    /// <summary>
    /// Claims due pending reminders for background workers using FOR UPDATE SKIP LOCKED on the partial pending index.
    /// </summary>
    Task<IReadOnlyList<Reminder>> ClaimDueRemindersAsync(
        DateTimeOffset nowUtc,
        int batchSize = 50,
        CancellationToken cancellationToken = default);

    Task MarkReminderFiredAsync(Guid reminderId, DateTimeOffset firedAt, CancellationToken cancellationToken = default);
    Task CancelReminderAsync(Guid userId, Guid reminderId, CancellationToken cancellationToken = default);
    Task CancelPendingRemindersForApplicationAsync(Guid userId, Guid applicationId, ReminderKind? kind = null, CancellationToken cancellationToken = default);
}
