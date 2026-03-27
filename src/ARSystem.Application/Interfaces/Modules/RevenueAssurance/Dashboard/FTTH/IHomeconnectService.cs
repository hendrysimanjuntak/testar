using ARSystem.Domain.Models.ViewModels.Dashboard.FTTH;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.Dashboard.FTTH
{
    public interface IHomeconnectService
    {
        Task<IEnumerable<vmFTTHDashboardStatistic>> Statistic(vmFTTHDashboard vmFTTHDashboard);
        Task<IEnumerable<vmFTTHDashboardStatistic>> Summary(vmFTTHDashboard vmFTTHDashboard);
        Task<IEnumerable<vmDashboardGraph>> Chart(vmFTTHDashboard vmFTTHDashboard);
        Task<IEnumerable<vmFTTHDashboardSummaryPercentage>> SummaryDetail(vmFTTHDashboard vmFTTHDashboard);
    }
}
