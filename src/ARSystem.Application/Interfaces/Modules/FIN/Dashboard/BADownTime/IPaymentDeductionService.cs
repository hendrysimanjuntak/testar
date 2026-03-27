using ARSystem.Domain.Models.Datatables.FIN.StopAccrue;
using ARSystem.Domain.Models.ViewModels.Dashboard.ARD;
using ARSystem.Domain.Models.ViewModels.Dashboard.FTTH;

namespace ARSystem.Application.Interfaces.Modules.FIN.Dashboard.BADownTime
{
    public interface IPaymentDeductionService
    {
        Task<IEnumerable<vmPaymentDeductionDashboardStatic>> Statistic(vmPaymentDeductionDashboard vmFTTHDashboard);
        //Task<IEnumerable<vmFTTHDashboardStatistic>> Summary(vmFTTHDashboard vmFTTHDashboard);
        Task<IEnumerable<vmDashboardBADTPie>> Chart(dtBADownTimeRequest dtBADownTimeRequest);
        //Task<IEnumerable<vmFTTHDashboardSummaryPercentage>> SummaryDetail(vmFTTHDashboard vmFTTHDashboard);
    }
}
