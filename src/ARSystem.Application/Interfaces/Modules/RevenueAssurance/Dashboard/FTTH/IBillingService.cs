using ARSystem.Domain.Models.ViewModels.Dashboard.FTTH;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.Dashboard.FTTH
{
    public interface IBillingService
    {
        Task<IEnumerable<vmFTTHDashboardStatistic>> Statistic(vmFTTHDashboardBilling vmFTTHDashboardBilling);
        Task<IEnumerable<vmFTTHDashboardSummaryBilling>> Summary(vmFTTHDashboardBilling vmFTTHDashboardBilling);
        Task<IEnumerable<vmFTTHDashboardSummaryBillingAmount>> SummaryAmount(vmFTTHDashboardBilling vmFTTHDashboardBilling);
    }
}
