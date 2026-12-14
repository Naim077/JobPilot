using System.Data;
using System.Net;
using JP.DataAccess.Interface;
using JP.DataAccess.Interface.Models;
using JP.Entities.Enums;
using JP.Entities.Operations;
using JP.Entities.ValueObjects;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace JP.DataAccess.Implementation;

/// <summary>
/// EF Core 10 implementation for Module I (Atomic Daily Usage Counters &amp; Append-Only Audit Log).
/// </summary>
public sealed class OperationsRepository : IOperationsRepository
{
    private readonly ApplicationDbContext _context;

    public OperationsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UsageCounter?> GetUsageCounterAsync(Guid userId, DateOnly localDay, CancellationToken cancellationToken = default)
        => await _context.UsageCounters
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.UserId == userId && c.Day == localDay, cancellationToken);

    public async Task<IReadOnlyList<UsageCounter>> GetUsageHistoryAsync(
        Guid userId,
        DateOnly fromDay,
        DateOnly toDay,
        CancellationToken cancellationToken = default)
        => await _context.UsageCounters
            .AsNoTracking()
            .Where(c => c.UserId == userId && c.Day >= fromDay && c.Day <= toDay)
            .OrderByDescending(c => c.Day)
            .ToListAsync(cancellationToken);

    public async Task<int?> TryIncrementDailyEmailCountAsync(
        Guid userId,
        DateOnly localDay,
        int dailyCap,
        CancellationToken cancellationToken = default)
        => await TryIncrementDailyCounterAsync(userId, localDay, dailyCap, "emails_sent", cancellationToken);

    public async Task<int?> TryIncrementDailyFormCountAsync(
        Guid userId,
        DateOnly localDay,
        int dailyCap,
        CancellationToken cancellationToken = default)
        => await TryIncrementDailyCounterAsync(userId, localDay, dailyCap, "forms_submitted", cancellationToken);

    private async Task<int?> TryIncrementDailyCounterAsync(
        Guid userId,
        DateOnly localDay,
        int dailyCap,
        string counterColumn,
        CancellationToken cancellationToken)
    {
        if (dailyCap <= 0)
        {
            return null;
        }

        var isEmail = counterColumn == "emails_sent";
        var initialEmails = isEmail ? 1 : 0;
        var initialForms = isEmail ? 0 : 1;

        var sql = $"""
            MERGE usage_counters WITH (HOLDLOCK) AS target
            USING (SELECT @userId AS user_id, @localDay AS [day]) AS source
            ON target.user_id = source.user_id AND target.[day] = source.[day]
            WHEN MATCHED AND target.{counterColumn} < @dailyCap THEN
                UPDATE SET {counterColumn} = target.{counterColumn} + 1
            WHEN NOT MATCHED THEN
                INSERT (user_id, [day], emails_sent, forms_submitted, llm_tokens)
                VALUES (source.user_id, source.[day], {initialEmails}, {initialForms}, 0)
            OUTPUT inserted.{counterColumn};
            """;

        var conn = _context.Database.GetDbConnection();
        var shouldClose = conn.State != ConnectionState.Open;
        if (shouldClose)
        {
            await conn.OpenAsync(cancellationToken);
        }

        try
        {
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.Transaction = _context.Database.CurrentTransaction?.GetDbTransaction();
            cmd.Parameters.Add(new SqlParameter("@userId", SqlDbType.UniqueIdentifier) { Value = userId });
            cmd.Parameters.Add(new SqlParameter("@localDay", SqlDbType.Date) { Value = localDay.ToDateTime(TimeOnly.MinValue) });
            cmd.Parameters.Add(new SqlParameter("@dailyCap", SqlDbType.Int) { Value = dailyCap });

            var result = await cmd.ExecuteScalarAsync(cancellationToken);
            return result is null or DBNull ? null : Convert.ToInt32(result);
        }
        finally
        {
            if (shouldClose)
            {
                await conn.CloseAsync();
            }
        }
    }

    public async Task AddLlmTokensAsync(
        Guid userId,
        DateOnly localDay,
        long tokens,
        CancellationToken cancellationToken = default)
    {
        if (tokens <= 0)
        {
            return;
        }

        await _context.Database.ExecuteSqlInterpolatedAsync($"""
            MERGE usage_counters WITH (HOLDLOCK) AS target
            USING (SELECT {userId} AS user_id, {localDay} AS [day]) AS source
            ON target.user_id = source.user_id AND target.[day] = source.[day]
            WHEN MATCHED THEN
                UPDATE SET llm_tokens = target.llm_tokens + {tokens}
            WHEN NOT MATCHED THEN
                INSERT (user_id, [day], emails_sent, forms_submitted, llm_tokens)
                VALUES (source.user_id, source.[day], 0, 0, {tokens});
            """,
            cancellationToken);
    }

    public async Task WriteAuditLogAsync(AuditLog logEntry, CancellationToken cancellationToken = default)
        => await _context.AuditLogs.AddAsync(logEntry, cancellationToken);

    public async Task WriteAuditLogAsync(
        Guid? userId,
        AuditActor actor,
        string action,
        string entityType,
        string entityId,
        AuditPayload? payload = null,
        IPAddress? ip = null,
        CancellationToken cancellationToken = default)
    {
        var entry = new AuditLog
        {
            UserId = userId,
            Actor = actor,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Payload = payload,
            Ip = ip,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _context.AuditLogs.AddAsync(entry, cancellationToken);
    }

    public async Task<PagedResult<AuditLog>> GetAuditLogsAsync(
        Guid? userId = null,
        string? entityType = null,
        string? entityId = null,
        DateTimeOffset? fromUtc = null,
        DateTimeOffset? toUtc = null,
        int page = 1,
        int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var safePage = Math.Max(1, page);
        var safeSize = Math.Clamp(pageSize, 1, 200);

        var query = _context.AuditLogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .AsQueryable();

        if (userId.HasValue)
        {
            query = query.Where(a => a.UserId == userId.Value);
        }

        if (!string.IsNullOrWhiteSpace(entityType))
        {
            query = query.Where(a => a.EntityType == entityType);
        }

        if (!string.IsNullOrWhiteSpace(entityId))
        {
            query = query.Where(a => a.EntityId == entityId);
        }

        if (fromUtc.HasValue)
        {
            query = query.Where(a => a.CreatedAt >= fromUtc.Value);
        }

        if (toUtc.HasValue)
        {
            query = query.Where(a => a.CreatedAt <= toUtc.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((safePage - 1) * safeSize)
            .Take(safeSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<AuditLog>(items, totalCount, safePage, safeSize);
    }

    public async Task AnonymizeAuditLogsForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await _context.AuditLogs
            .IgnoreQueryFilters()
            .Where(a => a.UserId == userId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(a => a.UserId, (Guid?)null),
                cancellationToken);
    }
}
