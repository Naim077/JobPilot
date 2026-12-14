using System.Net;
using JP.DataAccess.Interface.Models;
using JP.Entities.Enums;
using JP.Entities.Operations;
using JP.Entities.ValueObjects;

namespace JP.DataAccess.Interface;

/// <summary>
/// Module I (Operations): Atomic daily rate-limit counters (emails, forms, LLM tokens) and append-only audit logs.
/// </summary>
public interface IOperationsRepository
{
    // Atomic Usage Counters (Section 5: ON CONFLICT DO UPDATE WHERE < cap)
    Task<UsageCounter?> GetUsageCounterAsync(Guid userId, DateOnly localDay, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UsageCounter>> GetUsageHistoryAsync(Guid userId, DateOnly fromDay, DateOnly toDay, CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically increments emails_sent only if current count is strictly below dailyCap.
    /// Returns the new count on success, or null if the daily cap has been reached.
    /// </summary>
    Task<int?> TryIncrementDailyEmailCountAsync(Guid userId, DateOnly localDay, int dailyCap, CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically increments forms_submitted only if current count is strictly below dailyCap.
    /// Returns the new count on success, or null if the daily cap has been reached.
    /// </summary>
    Task<int?> TryIncrementDailyFormCountAsync(Guid userId, DateOnly localDay, int dailyCap, CancellationToken cancellationToken = default);

    Task AddLlmTokensAsync(Guid userId, DateOnly localDay, long tokens, CancellationToken cancellationToken = default);

    // Append-Only Audit Log (FR-11, NFR-9)
    Task WriteAuditLogAsync(AuditLog logEntry, CancellationToken cancellationToken = default);
    Task WriteAuditLogAsync(
        Guid? userId,
        AuditActor actor,
        string action,
        string entityType,
        string entityId,
        AuditPayload? payload = null,
        IPAddress? ip = null,
        CancellationToken cancellationToken = default);

    Task<PagedResult<AuditLog>> GetAuditLogsAsync(
        Guid? userId = null,
        string? entityType = null,
        string? entityId = null,
        DateTimeOffset? fromUtc = null,
        DateTimeOffset? toUtc = null,
        int page = 1,
        int pageSize = 50,
        CancellationToken cancellationToken = default);

    Task AnonymizeAuditLogsForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
