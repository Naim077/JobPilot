using JP.DataAccess.Interface.Models;

namespace JP.DataAccess.Interface;

/// <summary>
/// Cross-module read-only reporting for Dashboard KPIs (FR-9.1), Response Analytics (FR-9.2), and Data Export (FR-10.5).
/// </summary>
public interface IAnalyticsRepository
{
    Task<DashboardSummary> GetDashboardSummaryAsync(
        Guid userId,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ResponseRateMetric>> GetResponseRateByCvAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ResponseRateMetric>> GetResponseRateByMethodAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ResponseRateMetric>> GetResponseRateBySourceAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<UserExportSnapshot?> GetUserExportSnapshotAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
