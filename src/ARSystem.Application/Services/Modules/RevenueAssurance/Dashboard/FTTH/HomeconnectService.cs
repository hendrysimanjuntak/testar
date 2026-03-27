using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.Dashboard.FTTH;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.Dashboard.FTTH;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Linq.Expressions;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.Dashboard.FTTH
{
    public class HomeconnectService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IHomeconnectService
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

                        var hcInstallation = groupData
                            .Where(x => x.TenantStatusId == 2)
                            .Select(x => x.HomepassId)
                            .Distinct()
                            .ToList();

                        var hcUninstallation = groupData
                            .Where(x => x.TenantStatusId == 3)
                            .Select(x => x.HomepassId)
                            .Distinct()
                            .ToList();

                        return new vmFTTHDashboardStatistic
                        {
                            GroupDeploymentNumber = new List<int> { g.Key },
                            HCInstallation = hcInstallation.Count,
                            HCUninstallation = hcUninstallation.Count,
                            Connected = hcInstallation.Count - hcUninstallation.Count
                        };
                    })
                    .ToList().OrderBy(x => x.GroupDeploymentNumber.First()); ;

                return result;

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
                    .Where(x => x.TenantStatusId == 2 || x.TenantStatusId == 3)
                    .GroupBy(x => x.TenantStatusId)
                    .Select(g => new vmDashboardGraph
                    {
                        Label = g.Key == 2 ? "Installation" :
                                g.Key == 3 ? "Uninstallation" : "Unknown",
                        TotalItem = g.Count()
                    })
                    .ToList();

                return result;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw;
            }
        }
        public async Task<IEnumerable<vmFTTHDashboardSummaryPercentage>> SummaryDetail(vmFTTHDashboard vmFTTHDashboard)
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

                var trxData = (List<trxFTTHDashboard>)await trxFTTHDashboardService.GetListAsync(filter: customFilter);

                var grouped = trxData
                    .Where(x => x.RFADate.HasValue)
                    .GroupBy(x => new { x.RFADate.Value.Year, x.RFADate.Value.Month })
                    .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month);

                var resultList = new List<vmFTTHDashboardSummaryPercentage>();
                int termIndex = 1;
                int previousTotalHomepass = 0;
                int runningConnected = 0;

                foreach (var group in grouped)
                {
                    var data = group.ToList();

                    int add = data.Where(x => x.TenantStatusId == 1).Select(x => x.HomepassId).Distinct().Count();
                    int reduce = data.Where(x => x.TenantStatusId == 5).Select(x => x.HomepassId).Distinct().Count();
                    int newConnected = data.Where(x => x.TenantStatusId == 2).Select(x => x.HomepassId).Distinct().Count();
                    int dismantle = data.Where(x => x.TenantStatusId == 3).Select(x => x.HomepassId).Distinct().Count();

                    int currentHomepass = previousTotalHomepass;
                    int totalHomepass = currentHomepass - reduce + add;

                    runningConnected += newConnected - dismantle;
                    
                    decimal percentage = totalHomepass > 0
                        ? ((decimal)runningConnected / totalHomepass) * 100
                        : 0;

                    string period = new DateTime(group.Key.Year, group.Key.Month, 1)
                        .ToString("MMM yyyy", new CultureInfo("en-US"));

                    resultList.Add(new vmFTTHDashboardSummaryPercentage
                    {
                        Term = termIndex++,
                        Period = period,
                        Homepass = currentHomepass,
                        Reduce = reduce,
                        Installed = add,
                        TotalHomepass = totalHomepass,
                        NewHomeConnected = newConnected,
                        Dismantle = dismantle,
                        TotalConnected = runningConnected,
                        PercentageConnected = Math.Round(percentage, 2)
                    });

                    previousTotalHomepass = totalHomepass;
                }

                return resultList;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw;
            }
        }
    }
}
