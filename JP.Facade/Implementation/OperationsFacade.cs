using System.Net;
using JP.DataAccess.Interface;
using JP.DataAccess.Interface.Models;
using JP.Entities.Enums;
using JP.Entities.Operations;
using JP.Entities.ValueObjects;
using JP.Facade.Common;
using JP.Facade.Interface;

namespace JP.Facade.Implementation;

public sealed class OperationsFacade : IOperationsFacade
{
    private readonly IUnitOfWork _uow;

    public OperationsFacade(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<FacadeResult<UsageCounter?>> GetDailyUsageAsync(Guid userId, DateOnly localDay, CancellationToken cancellationToken = default)
        => FacadeResult<UsageCounter?>.Success(await _uow.Operations.GetUsageCounterAsync(userId, localDay, cancellationToken));

    public async Task<FacadeResult<IReadOnlyList<UsageCounter>>> GetUsageHistoryAsync(
        Guid userId,
        DateOnly fromDay,
        DateOnly toDay,
        CancellationToken cancellationToken = default)
    {
        if (toDay < fromDay)
            return FacadeResult<IReadOnlyList<UsageCounter>>.Failure(FacadeErrorCode.ValidationFailed, "toDay cannot be earlier than fromDay.");

        return FacadeResult<IReadOnlyList<UsageCounter>>.Success(
            await _uow.Operations.GetUsageHistoryAsync(userId, fromDay, toDay, cancellationToken));
    }

    public async Task<FacadeResult> RecordLlmUsageAsync(Guid userId, DateOnly localDay, long tokens, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty || tokens <= 0)
            return FacadeResult.Failure(FacadeErrorCode.ValidationFailed, "Valid UserId and positive token count are required.");

        await _uow.Operations.AddLlmTokensAsync(userId, localDay, tokens, cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult> RecordAuditAsync(
        Guid? userId,
        AuditActor actor,
        string action,
        string entityType,
        string entityId,
        AuditPayload? payload = null,
        IPAddress? ip = null,
        CancellationToken cancellationToken = default)
    {
        var v = new ValidationCollector()
            .Required(action, nameof(action), 150)
            .Required(entityType, nameof(entityType), 100)
            .Required(entityId, nameof(entityId), 100);

        if (v.HasErrors)
            return v.ToResult();

        await _uow.Operations.WriteAuditLogAsync(userId, actor, action.Trim(), entityType.Trim(), entityId.Trim(), payload, ip, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacadeResult.Success();
    }

    public async Task<FacadeResult<PagedResult<AuditLog>>> QueryAuditLogsAsync(
        Guid? userId = null,
        string? entityType = null,
        string? entityId = null,
        DateTimeOffset? fromUtc = null,
        DateTimeOffset? toUtc = null,
        int page = 1,
        int pageSize = 50,
        CancellationToken cancellationToken = default)
        => FacadeResult<PagedResult<AuditLog>>.Success(
            await _uow.Operations.GetAuditLogsAsync(userId, entityType, entityId, fromUtc, toUtc, page, pageSize, cancellationToken));
}
