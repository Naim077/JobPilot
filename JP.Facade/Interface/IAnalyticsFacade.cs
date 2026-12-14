using JP.DataAccess.Interface.Models;
using JP.Facade.Common;

namespace JP.Facade.Interface;

public interface IAnalyticsFacade
{
    Task<FacadeResult<DashboardSummary>> GetDashboardSummaryAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<IReadOnlyList<ResponseRateMetric>>> GetResponseRateByCvAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<IReadOnlyList<ResponseRateMetric>>> GetResponseRateByMethodAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<IReadOnlyList<ResponseRateMetric>>> GetResponseRateBySourceAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FacadeResult<UserExportSnapshot>> ExportUserDataAsync(Guid userId, CancellationToken cancellationToken = default);
}
