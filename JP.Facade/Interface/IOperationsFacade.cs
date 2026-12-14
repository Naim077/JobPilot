using System.Net;
using JP.DataAccess.Interface.Models;
using JP.Entities.Enums;
using JP.Entities.Operations;
using JP.Entities.ValueObjects;
using JP.Facade.Common;

namespace JP.Facade.Interface;

public interface IOperationsFacade
{
    Task<FacadeResult<UsageCounter?>> GetDailyUsageAsync(Guid userId, DateOnly localDay, CancellationToken cancellationToken = default);
    Task<FacadeResult<IReadOnlyList<UsageCounter>>> GetUsageHistoryAsync(Guid userId, DateOnly fromDay, DateOnly toDay, CancellationToken cancellationToken = default);
    Task<FacadeResult> RecordLlmUsageAsync(Guid userId, DateOnly localDay, long tokens, CancellationToken cancellationToken = default);

    Task<FacadeResult> RecordAuditAsync(
        Guid? userId,
        AuditActor actor,
        string action,
        string entityType,
        string entityId,
        AuditPayload? payload = null,
        IPAddress? ip = null,
        CancellationToken cancellationToken = default);

    Task<FacadeResult<PagedResult<AuditLog>>> QueryAuditLogsAsync(
        Guid? userId = null,
        string? entityType = null,
        string? entityId = null,
        DateTimeOffset? fromUtc = null,
        DateTimeOffset? toUtc = null,
        int page = 1,
        int pageSize = 50,
        CancellationToken cancellationToken = default);
}
