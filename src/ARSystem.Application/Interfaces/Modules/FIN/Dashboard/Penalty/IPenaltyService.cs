using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.Dashboard.ARD;
using ARSystem.Domain.Models.ViewModels.Dashboard.FTTH;

namespace ARSystem.Application.Interfaces.Modules.FIN.Dashboard.Penalty
{
    public interface IPenaltyService
    {
        
        Task<IEnumerable<vwPenaltyOperator>> Chart(vmDashboardPenalty vmDashboardPenalty);
        Task<IEnumerable<vwPenaltyOperator>> Summary(vmDashboardPenalty vmDashboardPenalty);
        Task<IEnumerable<vwPenaltyOperatorMonth>> SummaryMonth(vmDashboardPenalty vmDashboardPenalty);
        Task<IEnumerable<vwPenaltyOperator>> SummaryDetail(vmDashboardPenalty vmDashboardPenalty);

        Task<byte[]> ExportSummaryExcel(vmDashboardPenalty vmDashboardPenalty);
        Task<byte[]> ExportSummaryMonthExcel(vmDashboardPenalty vmDashboardPenalty);

    }
}
