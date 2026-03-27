using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.Dashboard.FTTH;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.Dashboard.FTTH;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.Dashboard.FTTH
{
    public class HomepassService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IHomepassService
    {
        public async Task<IEnumerable<vmFTTHDashboardStatistic>> Statistic(vmFTTHDashboard vmFTTHDashboard)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                List<trxFTTHDashboard> trxFTTHDashboard = new();

                var trxFTTHDashboardService = serviceProvider.GetRequiredService<ItrxFTTHDashboardService>();
                Expression<Func<trxFTTHDashboard, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(vmFTTHDashboard.vOperator))
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.CustomerId == vmFTTHDashboard.vOperator)!;
                }
                if (vmFTTHDashboard.vRegion > 0)
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.RegionId == vmFTTHDashboard.vRegion)!;
                }
                if (vmFTTHDashboard.vDeploymentGroup > 0)
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.GroupDeploymentNumber == vmFTTHDashboard.vDeploymentGroup)!;
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHDashboard.vCluster))
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.ClusterCode == vmFTTHDashboard.vCluster)!;
                }
                if (vmFTTHDashboard.vConnectedYear.HasValue && vmFTTHDashboard.vConnectedYear > 0)
                {
                    int year = vmFTTHDashboard.vConnectedYear.Value;
                    DateTime startDate = new DateTime(year, 1, 1);
                    DateTime endDate = new DateTime(year, 12, 31);

                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter,
                        f => f.RFADate.HasValue && f.RFADate.Value >= startDate && f.RFADate.Value <= endDate)!;
                }
                if (vmFTTHDashboard.vQuarter > 0 && vmFTTHDashboard.vQuarter <= 4)
                {
                    int year = vmFTTHDashboard.vConnectedYear ?? DateTime.Now.Year;
                    DateTime quarterStart = new DateTime(year, 1 + 3 * (vmFTTHDashboard.vQuarter.Value - 1), 1);
                    DateTime quarterEnd = quarterStart.AddMonths(3).AddDays(-1);

                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter,
                        f => f.RFADate.HasValue && f.RFADate.Value >= quarterStart && f.RFADate.Value <= quarterEnd)!;
                }
                
                trxFTTHDashboard = (List<trxFTTHDashboard>)await trxFTTHDashboardService.GetListAsync(filter: customFilter);

                var rfsHomepass = trxFTTHDashboard.Select(x => x.HomepassId).ToList();
                var rfsHomepassRevoke = trxFTTHDashboard.Where(x => x.TenantStatusId == 5).Select(x => x.HomepassId).ToList();
                var hcInstallation = trxFTTHDashboard.Where(x => x.TenantStatusId == 2).Select(x => x.HomepassId).ToList();
                var hcUninstallation = trxFTTHDashboard.Where(x => x.TenantStatusId == 3).Select(x => x.HomepassId).ToList();
                var percentage = rfsHomepass.Count() > 0 ? (hcInstallation.Count() * 100 / rfsHomepass.Count()) : 0;

                var result = new vmFTTHDashboardStatistic
                {
                    RFSHomepass = rfsHomepass.Count(),
                    RFSHomepassRevoke = rfsHomepassRevoke.Count(),
                    HCInstallation = hcInstallation.Count(),
                    HCUninstallation = hcUninstallation.Count(),
                    Percentage = percentage
                };
                return new List<vmFTTHDashboardStatistic> { result };
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }
        public async Task<IEnumerable<vmDashboardGraph>> Chart(vmFTTHDashboard vmFTTHDashboard)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var trxFTTHDashboardService = serviceProvider.GetRequiredService<ItrxFTTHDashboardService>();
                Expression<Func<trxFTTHDashboard, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(vmFTTHDashboard.vOperator))
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.CustomerId == vmFTTHDashboard.vOperator)!;
                }
                if (vmFTTHDashboard.vRegion > 0)
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.RegionId == vmFTTHDashboard.vRegion)!;
                }
                if (vmFTTHDashboard.vDeploymentGroup > 0)
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.GroupDeploymentNumber == vmFTTHDashboard.vDeploymentGroup)!;
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHDashboard.vCluster))
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.ClusterCode == vmFTTHDashboard.vCluster)!;
                }
                if (vmFTTHDashboard.vConnectedYear.HasValue && vmFTTHDashboard.vConnectedYear > 0)
                {
                    int year = vmFTTHDashboard.vConnectedYear.Value;
                    DateTime startDate = new DateTime(year, 1, 1);
                    DateTime endDate = new DateTime(year, 12, 31);

                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter,
                        f => f.RFADate.HasValue && f.RFADate.Value >= startDate && f.RFADate.Value <= endDate)!;
                }
                if (vmFTTHDashboard.vQuarter > 0 && vmFTTHDashboard.vQuarter <= 4)
                {
                    int year = vmFTTHDashboard.vConnectedYear ?? DateTime.Now.Year;
                    DateTime quarterStart = new DateTime(year, 1 + 3 * (vmFTTHDashboard.vQuarter.Value - 1), 1);
                    DateTime quarterEnd = quarterStart.AddMonths(3).AddDays(-1);

                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter,
                        f => f.RFADate.HasValue && f.RFADate.Value >= quarterStart && f.RFADate.Value <= quarterEnd)!;
                }

                var trxFTTHDashboard = await trxFTTHDashboardService.GetListAsync(filter: customFilter);

                var result = trxFTTHDashboard
                    .Where(x => x.RFADate.HasValue)
                    .GroupBy(x => x.RFADate.Value.Month)
                    .Select(g => new vmDashboardGraph
                    {
                        Month = g.Key,
                        TotalAmount = g.Sum(x => (long)x.Amount),
                        TotalItem = g.Count()
                    })
                    .OrderBy(x => x.Month)
                    .ToList();

                return result;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw;
            }
        }
        public async Task<IEnumerable<vmFTTHDashboardStatistic>> Summary(vmFTTHDashboard vmFTTHDashboard)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                List<trxFTTHDashboard> trxFTTHDashboard = new();

                var trxFTTHDashboardService = serviceProvider.GetRequiredService<ItrxFTTHDashboardService>();
                Expression<Func<trxFTTHDashboard, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(vmFTTHDashboard.vOperator))
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.CustomerId == vmFTTHDashboard.vOperator)!;
                }
                if (vmFTTHDashboard.vRegion > 0)
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.RegionId == vmFTTHDashboard.vRegion)!;
                }
                if (vmFTTHDashboard.vDeploymentGroup > 0)
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.GroupDeploymentNumber == vmFTTHDashboard.vDeploymentGroup)!;
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHDashboard.vCluster))
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.ClusterCode == vmFTTHDashboard.vCluster)!;
                }
                if (vmFTTHDashboard.vConnectedYear.HasValue && vmFTTHDashboard.vConnectedYear > 0)
                {
                    int year = vmFTTHDashboard.vConnectedYear.Value;
                    DateTime startDate = new DateTime(year, 1, 1);
                    DateTime endDate = new DateTime(year, 12, 31);

                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter,
                        f => f.RFADate.HasValue && f.RFADate.Value >= startDate && f.RFADate.Value <= endDate)!;
                }
                if (vmFTTHDashboard.vQuarter > 0 && vmFTTHDashboard.vQuarter <= 4)
                {
                    int year = vmFTTHDashboard.vConnectedYear ?? DateTime.Now.Year;
                    DateTime quarterStart = new DateTime(year, 1 + 3 * (vmFTTHDashboard.vQuarter.Value - 1), 1);
                    DateTime quarterEnd = quarterStart.AddMonths(3).AddDays(-1);

                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter,
                        f => f.RFADate.HasValue && f.RFADate.Value >= quarterStart && f.RFADate.Value <= quarterEnd)!;
                }

                trxFTTHDashboard = (List<trxFTTHDashboard>)await trxFTTHDashboardService.GetListAsync(filter: customFilter);

                var result = trxFTTHDashboard
                    .GroupBy(x => x.GroupDeploymentNumber)
                    .Select(g =>
                    {
                        var groupData = g.ToList();

                        var rfsHomepass = groupData
                            .Select(x => x.HomepassId)
                            .Distinct()
                            .ToList();

                        var hcInstallation = groupData
                            .Where(x => x.TenantStatusId == 2)
                            .Select(x => x.HomepassId)
                            .Distinct()
                            .ToList();

                        var rfsHomepassRevoke = groupData
                            .Where(x => x.TenantStatusId == 5)
                            .Select(x => x.HomepassId)
                            .Distinct()
                            .ToList();

                        return new vmFTTHDashboardStatistic
                        {
                            GroupDeploymentNumber = new List<int> { g.Key },
                            RFSHomepass = rfsHomepass.Count,
                            RFSHomepassRevoke = rfsHomepassRevoke.Count,
                            HCInstallation = hcInstallation.Count,
                            Percentage = rfsHomepass.Count > 0
                                ? (hcInstallation.Count * 100 / rfsHomepass.Count)
                                : 0
                        };
                    })
                    .ToList().OrderBy(x => x.GroupDeploymentNumber.First());

                return result;

            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }
        public async Task<IEnumerable<vmFTTHDashboardSummaryDetail>> SummaryDetail(vmFTTHDashboard vmFTTHDashboard)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                List<trxFTTHDashboard> trxFTTHDashboard = new();

                var trxFTTHDashboardService = serviceProvider.GetRequiredService<ItrxFTTHDashboardService>();
                Expression<Func<trxFTTHDashboard, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(vmFTTHDashboard.vOperator))
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.CustomerId == vmFTTHDashboard.vOperator)!;
                }
                if (vmFTTHDashboard.vRegion > 0)
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.RegionId == vmFTTHDashboard.vRegion)!;
                }
                if (vmFTTHDashboard.vDeploymentGroup > 0)
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.GroupDeploymentNumber == vmFTTHDashboard.vDeploymentGroup)!;
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHDashboard.vCluster))
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.ClusterCode == vmFTTHDashboard.vCluster)!;
                }
                if (vmFTTHDashboard.vConnectedYear.HasValue && vmFTTHDashboard.vConnectedYear > 0)
                {
                    int year = vmFTTHDashboard.vConnectedYear.Value;
                    DateTime startDate = new DateTime(year, 1, 1);
                    DateTime endDate = new DateTime(year, 12, 31);

                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter,
                        f => f.RFADate.HasValue && f.RFADate.Value >= startDate && f.RFADate.Value <= endDate)!;
                }
                if (vmFTTHDashboard.vQuarter > 0 && vmFTTHDashboard.vQuarter <= 4)
                {
                    int year = vmFTTHDashboard.vConnectedYear ?? DateTime.Now.Year;
                    DateTime quarterStart = new DateTime(year, 1 + 3 * (vmFTTHDashboard.vQuarter.Value - 1), 1);
                    DateTime quarterEnd = quarterStart.AddMonths(3).AddDays(-1);

                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter,
                        f => f.RFADate.HasValue && f.RFADate.Value >= quarterStart && f.RFADate.Value <= quarterEnd)!;
                }

                trxFTTHDashboard = (List<trxFTTHDashboard>)await trxFTTHDashboardService.GetListAsync(filter: customFilter);

                var result = trxFTTHDashboard
                    .GroupBy(x => 1)
                    .Select(g =>
                    {
                        var groupData = g.ToList();

                        var homepassTotal = groupData
                            .Select(x => x.HomepassId)
                            .Distinct()
                            .Count();

                        var monthlyInstall = groupData
                            .Where(x => x.TenantStatusId == 2 && x.RFADate.HasValue)
                            .GroupBy(x => x.RFADate.Value.Month)
                            .ToDictionary(g => g.Key, g => g.Select(x => x.HomepassId).Distinct().Count());

                        return new vmFTTHDashboardSummaryDetail
                        {
                            Total = homepassTotal,
                            Jan = monthlyInstall.GetValueOrDefault(1),
                            Feb = monthlyInstall.GetValueOrDefault(2),
                            Mar = monthlyInstall.GetValueOrDefault(3),
                            Apr = monthlyInstall.GetValueOrDefault(4),
                            May = monthlyInstall.GetValueOrDefault(5),
                            Jun = monthlyInstall.GetValueOrDefault(6),
                            Jul = monthlyInstall.GetValueOrDefault(7),
                            Aug = monthlyInstall.GetValueOrDefault(8),
                            Sep = monthlyInstall.GetValueOrDefault(9),
                            Oct = monthlyInstall.GetValueOrDefault(10),
                            Nov = monthlyInstall.GetValueOrDefault(11),
                            Dec = monthlyInstall.GetValueOrDefault(12),
                        };
                    })
                    .ToList();

                return result;

            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }
        public async Task<IEnumerable<vmFTTHDashboardSummaryDetailAmount>> SummaryDetailAmount(vmFTTHDashboard vmFTTHDashboard)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                List<trxFTTHDashboard> trxFTTHDashboard = new();

                var trxFTTHDashboardService = serviceProvider.GetRequiredService<ItrxFTTHDashboardService>();
                Expression<Func<trxFTTHDashboard, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(vmFTTHDashboard.vOperator))
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.CustomerId == vmFTTHDashboard.vOperator)!;
                }
                if (vmFTTHDashboard.vRegion > 0)
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.RegionId == vmFTTHDashboard.vRegion)!;
                }
                if (vmFTTHDashboard.vDeploymentGroup > 0)
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.GroupDeploymentNumber == vmFTTHDashboard.vDeploymentGroup)!;
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHDashboard.vCluster))
                {
                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.ClusterCode == vmFTTHDashboard.vCluster)!;
                }
                if (vmFTTHDashboard.vConnectedYear.HasValue && vmFTTHDashboard.vConnectedYear > 0)
                {
                    int year = vmFTTHDashboard.vConnectedYear.Value;
                    DateTime startDate = new DateTime(year, 1, 1);
                    DateTime endDate = new DateTime(year, 12, 31);

                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter,
                        f => f.RFADate.HasValue && f.RFADate.Value >= startDate && f.RFADate.Value <= endDate)!;
                }
                if (vmFTTHDashboard.vQuarter > 0 && vmFTTHDashboard.vQuarter <= 4)
                {
                    int year = vmFTTHDashboard.vConnectedYear ?? DateTime.Now.Year;
                    DateTime quarterStart = new DateTime(year, 1 + 3 * (vmFTTHDashboard.vQuarter.Value - 1), 1);
                    DateTime quarterEnd = quarterStart.AddMonths(3).AddDays(-1);

                    customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter,
                        f => f.RFADate.HasValue && f.RFADate.Value >= quarterStart && f.RFADate.Value <= quarterEnd)!;
                }

                trxFTTHDashboard = (List<trxFTTHDashboard>)await trxFTTHDashboardService.GetListAsync(filter: customFilter);

                var result = trxFTTHDashboard
                    .GroupBy(x => 1)
                    .Select(g =>
                    {
                        var groupData = g.ToList();

                        var homepassTotal = groupData
                            .Select(x => x.HomepassId)
                            .Distinct()
                            .Count();

                        var monthlyInstallAmount = groupData
                            .Where(x => x.TenantStatusId == 2 && x.RFADate.HasValue)
                            .GroupBy(x => x.RFADate.Value.Month)
                            .ToDictionary(
                                g => g.Key,
                                g => g
                                    .Select(x => (long)(x.Amount)).Sum());

                        return new vmFTTHDashboardSummaryDetailAmount
                        {
                            Total = homepassTotal,
                            Jan = monthlyInstallAmount.GetValueOrDefault(1),
                            Feb = monthlyInstallAmount.GetValueOrDefault(2),
                            Mar = monthlyInstallAmount.GetValueOrDefault(3),
                            Apr = monthlyInstallAmount.GetValueOrDefault(4),
                            May = monthlyInstallAmount.GetValueOrDefault(5),
                            Jun = monthlyInstallAmount.GetValueOrDefault(6),
                            Jul = monthlyInstallAmount.GetValueOrDefault(7),
                            Aug = monthlyInstallAmount.GetValueOrDefault(8),
                            Sep = monthlyInstallAmount.GetValueOrDefault(9),
                            Oct = monthlyInstallAmount.GetValueOrDefault(10),
                            Nov = monthlyInstallAmount.GetValueOrDefault(11),
                            Dec = monthlyInstallAmount.GetValueOrDefault(12),
                        };
                    })
                    .ToList();


                return result;

            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }
    }
}
