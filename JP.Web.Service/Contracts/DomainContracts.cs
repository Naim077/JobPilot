using System.ComponentModel.DataAnnotations;
using JP.Entities.Enums;
using JP.Entities.ValueObjects;

namespace JP.Web.Service.Contracts;

public sealed record SetAutomationPausedRequest(bool IsPaused);

public sealed record ResolveCompanyRequest(
    [Required] string Name,
    string? Domain = null,
    string? Website = null);

public sealed record RecordSourceRunRequest(
    [Required] string Status,
    string? Error = null);

public sealed record ChangePostingStateRequest(JobPostingState NewState);

public sealed record SaveMatchScoreRequest(
    [Range(0, 100)] short MatchScore,
    MatchExplanation Explanation);

public sealed record BlockCompanyRequest(
    [Required] Guid CompanyId,
    string? Reason = null);

public sealed record ToggleRuleActiveRequest(bool IsActive);

public sealed record TransitionStatusRequest(
    ApplicationStatus NewStatus,
    EventActor Actor = EventActor.User,
    string? Note = null,
    DateTimeOffset? AppliedAt = null);

public sealed record ApproveDraftRequest(bool AcknowledgeUnverifiedClaims = false);
public sealed record RejectDraftRequest(string? Reason = null);
public sealed record MarkDraftSentRequest(string? ProviderMessageId = null, int DailyEmailCap = 20);
public sealed record MarkDraftFailedRequest([Required] string Error);

public sealed record ScheduleInterviewRequest(
    [Required] Guid ApplicationId,
    InterviewKind Kind,
    InterviewStatus Status,
    DateTimeOffset ScheduledAt,
    [Required] string Timezone,
    int? DurationMinutes = 45,
    string? JoinUrl = null,
    string? PhoneNumber = null,
    string? Location = null,
    bool ScheduleCallReminders = true);

public sealed record UpdateInterviewStatusRequest(InterviewStatus Status);

public sealed record ScheduleReminderRequest(
    Guid? ApplicationId,
    Guid? InterviewId,
    ReminderKind Kind,
    DateTimeOffset DueAt,
    ReminderPayload? Payload = null);

public sealed record IngestMessageRequest(
    [Required] Guid ConnectedAccountId,
    [Required] string ProviderThreadId,
    [Required] string ProviderMessageId,
    string? Subject,
    [Required] string FromAddress,
    List<string>? ToAddresses,
    string? Snippet,
    MessageDirection Direction = MessageDirection.Inbound,
    DateTimeOffset? ReceivedAt = null);

public sealed record ApplyClassificationRequest(
    EmailClassification Classification,
    decimal Confidence,
    ExtractedEmailEntities? Extracted = null);

public sealed record ConfirmMessageMatchRequest([Required] Guid ApplicationId);

public sealed record QueueFormRunRequest(
    [Required] Guid ApplicationId,
    [Required] string Url,
    int DailyFormCap = 20);

public sealed record PauseFormRunRequest(NeedsActionReason Reason, string? Detail = null);

public sealed record CompleteFormRunRequest(
    string? ConfirmationStorageKey = null,
    string? ConfirmationText = null);

public sealed record FailFormRunRequest(
    [Required] string ErrorCode,
    string? ErrorDetail = null);

public sealed record RecordLlmUsageRequest(long Tokens, DateOnly? LocalDay = null);

public sealed record RecordAuditRequest(
    AuditActor Actor,
    [Required] string Action,
    [Required] string EntityType,
    [Required] string EntityId,
    AuditPayload? Payload = null);
