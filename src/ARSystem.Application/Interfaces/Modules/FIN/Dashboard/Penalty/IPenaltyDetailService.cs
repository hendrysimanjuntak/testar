using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.Dashboard.ARD;
using ARSystem.Domain.Models.ViewModels.Dashboard.FTTH;

namespace ARSystem.Application.Interfaces.Modules.FIN.Dashboard.Penalty
{
    public interface IPenaltyDetailService
    {
        Task<IEnumerable<vwDashboardPenaltyDetail>> GetDetailAsync(vmDashboardPenalty vmDashboardPenalty);
        Task<IEnumerable<vwDashboardPenaltyDetail>> GetDetailAllAsync(vmDashboardPenalty vmDashboardPenalty);
        Task<byte[]> ExportExcelAsync(vmDashboardPenalty vmDashboardPenalty);
        Task<byte[]> ExportExcelMonthAsync(vmDashboardPenalty vmDashboardPenalty);
    }
}
