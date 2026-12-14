using JP.DataAccess.Interface;
using JP.DataAccess.Interface.Models;
using JP.Facade.Common;
using JP.Facade.Interface;

namespace JP.Facade.Implementation;

public sealed class AnalyticsFacade : IAnalyticsFacade
{
    private readonly IUnitOfWork _uow;

    public AnalyticsFacade(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<FacadeResult<DashboardSummary>> GetDashboardSummaryAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            return FacadeResult<DashboardSummary>.Failure(FacadeErrorCode.ValidationFailed, "UserId is required.");

        var summary = await _uow.Analytics.GetDashboardSummaryAsync(userId, DateTimeOffset.UtcNow, cancellationToken);
        return FacadeResult<DashboardSummary>.Success(summary);
    }

    public async Task<FacadeResult<IReadOnlyList<ResponseRateMetric>>> GetResponseRateByCvAsync(Guid userId, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<ResponseRateMetric>>.Success(await _uow.Analytics.GetResponseRateByCvAsync(userId, cancellationToken));

    public async Task<FacadeResult<IReadOnlyList<ResponseRateMetric>>> GetResponseRateByMethodAsync(Guid userId, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<ResponseRateMetric>>.Success(await _uow.Analytics.GetResponseRateByMethodAsync(userId, cancellationToken));

    public async Task<FacadeResult<IReadOnlyList<ResponseRateMetric>>> GetResponseRateBySourceAsync(Guid userId, CancellationToken cancellationToken = default)
        => FacadeResult<IReadOnlyList<ResponseRateMetric>>.Success(await _uow.Analytics.GetResponseRateBySourceAsync(userId, cancellationToken));

    public async Task<FacadeResult<UserExportSnapshot>> ExportUserDataAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            return FacadeResult<UserExportSnapshot>.Failure(FacadeErrorCode.ValidationFailed, "UserId is required.");

        var snapshot = await _uow.Analytics.GetUserExportSnapshotAsync(userId, cancellationToken);
        return snapshot is null
            ? FacadeResult<UserExportSnapshot>.Failure(FacadeErrorCode.NotFound, "User export snapshot could not be generated.")
            : FacadeResult<UserExportSnapshot>.Success(snapshot);
    }
}
