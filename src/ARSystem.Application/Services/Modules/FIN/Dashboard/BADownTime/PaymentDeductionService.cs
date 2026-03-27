using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.Dashboard.ARD;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;
using ARSystem.Application.Interfaces.Modules.FIN.Dashboard.BADownTime;
using ARSystem.Domain.Models.ViewModels.BADownTime;
using ARSystem.Domain.Models.ViewModels.Dashboard.FTTH;
using ARSystem.Domain.Models.Datatables.FIN.StopAccrue;
using DocumentFormat.OpenXml.Spreadsheet;




namespace ARSystem.Application.Services.Modules.FIN.Dashboard.BADownTime
{
    public class PaymentDeductionService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IPaymentDeductionService
    {
        public async Task<IEnumerable<vmPaymentDeductionDashboardStatic>> Statistic(vmPaymentDeductionDashboard vmPaymentDeductionDashboard)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                List<trxBADownTime> trxBADownTime = new();

                var trxBADownTimeService = serviceProvider.GetRequiredService<ItrxBADownTimeService>();
                Expression<Func<trxBADownTime, bool>>? customFilter = null;

                //if (!string.IsNullOrWhiteSpace(vmPaymentDeductionDashboard.fsYear))
                //{
                //    customFilter = trxBADownTimeService.CombineFiltersHelper(customFilter, f => f.CustomerId == vmPaymentDeductionDashboard.fsYear)!;
                //}


                trxBADownTime = (List<trxBADownTime>)await trxBADownTimeService.GetListAsync(filter: customFilter);

                var rfsSubmitted = trxBADownTime.Where(x => x.StatusID == 2).Select(x => x.ID).ToList(); //Status ID = 2
                var rfsReceived = trxBADownTime.Where(x => x.StatusID == 3).Select(x => x.ID).ToList(); //Status ID = 3
                var rfsRejected = trxBADownTime.Where(x => x.StatusID == 4).Select(x => x.ID).ToList(); //Status ID = 4
                var rfsTotalRequest = trxBADownTime.Select(x => x.ID).ToList();

                //var percentage = rfsHomepass.Count() > 0 ? (hcInstallation.Count() * 100 / rfsHomepass.Count()) : 0;

                var result = new vmPaymentDeductionDashboardStatic
                {
                    RFSSubmitted = rfsSubmitted.Count(),
                    RFSReceived = rfsReceived.Count(),
                    RFSRejected = rfsRejected.Count(),
                    RFSTotalRequest = rfsTotalRequest.Count(),
                };
                return new List<vmPaymentDeductionDashboardStatic> { result };
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }
        //public async Task<IEnumerable<vmFTTHDashboardStatistic>> Summary(vmFTTHDashboard vmFTTHDashboard)
        //{
        //    var uow = unitOfWorkFactory.Create();
        //    try
        //    {
        //        List<trxFTTHDashboard> trxFTTHDashboard = new();

        //        var trxFTTHDashboardService = serviceProvider.GetRequiredService<ItrxFTTHDashboardService>();
        //        Expression<Func<trxFTTHDashboard, bool>>? customFilter = null;

        //        if (!string.IsNullOrWhiteSpace(vmFTTHDashboard.vOperator))
        //        {
        //            customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.CustomerId == vmFTTHDashboard.vOperator)!;
        //        }
        //        if (vmFTTHDashboard.vRegion > 0)
        //        {
        //            customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.RegionId == vmFTTHDashboard.vRegion)!;
        //        }
        //        if (vmFTTHDashboard.vDeploymentGroup > 0)
        //        {
        //            customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.GroupDeploymentNumber == vmFTTHDashboard.vDeploymentGroup)!;
        //        }
        //        if (!string.IsNullOrWhiteSpace(vmFTTHDashboard.vCluster))
        //        {
        //            customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.ClusterCode == vmFTTHDashboard.vCluster)!;
        //        }
        //        if (vmFTTHDashboard.vConnectedYear.HasValue && vmFTTHDashboard.vConnectedYear > 0)
        //        {
        //            int year = vmFTTHDashboard.vConnectedYear.Value;
        //            DateTime startDate = new DateTime(year, 1, 1);
        //            DateTime endDate = new DateTime(year, 12, 31);

        //            customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter,
        //                f => f.RFADate.HasValue && f.RFADate.Value >= startDate && f.RFADate.Value <= endDate)!;
        //        }
        //        if (vmFTTHDashboard.vQuarter > 0 && vmFTTHDashboard.vQuarter <= 4)
        //        {
        //            int year = vmFTTHDashboard.vConnectedYear ?? DateTime.Now.Year;
        //            DateTime quarterStart = new DateTime(year, 1 + 3 * (vmFTTHDashboard.vQuarter.Value - 1), 1);
        //            DateTime quarterEnd = quarterStart.AddMonths(3).AddDays(-1);

        //            customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter,
        //                f => f.RFADate.HasValue && f.RFADate.Value >= quarterStart && f.RFADate.Value <= quarterEnd)!;
        //        }

        //        trxFTTHDashboard = (List<trxFTTHDashboard>)await trxFTTHDashboardService.GetListAsync(filter: customFilter);

        //        var result = trxFTTHDashboard
        //            .GroupBy(x => x.GroupDeploymentNumber)
        //            .Select(g =>
        //            {
        //                var groupData = g.ToList();

        //                var hcInstallation = groupData
        //                    .Where(x => x.TenantStatusId == 2)
        //                    .Select(x => x.HomepassId)
        //                    .Distinct()
        //                    .ToList();

        //                var hcUninstallation = groupData
        //                    .Where(x => x.TenantStatusId == 3)
        //                    .Select(x => x.HomepassId)
        //                    .Distinct()
        //                    .ToList();

        //                return new vmFTTHDashboardStatistic
        //                {
        //                    GroupDeploymentNumber = new List<int> { g.Key },
        //                    HCInstallation = hcInstallation.Count,
        //                    HCUninstallation = hcUninstallation.Count,
        //                    Connected = hcInstallation.Count - hcUninstallation.Count
        //                };
        //            })
        //            .ToList().OrderBy(x => x.GroupDeploymentNumber.First()); ;

        //        return result;

        //    }
        //    catch (Exception ex)
        //    {
        //        await uow.RollbackAsync();
        //        throw ex;
        //    }
        //}
        public async Task<IEnumerable<vmDashboardBADTPie>> Chart(dtBADownTimeRequest dtBADownTimeRequest)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var vwBADownTimeService = serviceProvider.GetRequiredService<IvwBADownTimeService>();
                Expression<Func<vwBADownTime, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(dtBADownTimeRequest.Remarks))
                {
                    customFilter = vwBADownTimeService.CombineFiltersHelper(customFilter, f => f.StatusID == dtBADownTimeRequest.StatusID)!;
                }

                var vwBADownTime = await vwBADownTimeService.GetListAsync(filter: customFilter);
                int totalRows = vwBADownTime.Count();

                var result = vwBADownTime
                    .GroupBy(x => x.OperatorID)
                    .Select(g => new
                    {
                        OperatorID = g.Key,
                        Total = g.Count(),
                        Percentage = totalRows > 0 ? (g.Count() * 100.0 / totalRows) : 0
                    })
                    .OrderByDescending(x => x.Total)
                    .Take(5)
                    .Select(g => new vmDashboardBADTPie
                    {
                        Label = g.OperatorID ?? "Unknown",
                        TotalItem = g.Total,
                        Percentage = Math.Round(g.Percentage, 2)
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


        //public async Task<IEnumerable<vmFTTHDashboardSummaryPercentage>> SummaryDetail(vmFTTHDashboard vmFTTHDashboard)
        //{
        //    var uow = unitOfWorkFactory.Create();
        //    try
        //    {
        //        var trxFTTHDashboardService = serviceProvider.GetRequiredService<ItrxFTTHDashboardService>();
        //        Expression<Func<trxFTTHDashboard, bool>>? customFilter = null;

        //        if (!string.IsNullOrWhiteSpace(vmFTTHDashboard.vOperator))
        //        {
        //            customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.CustomerId == vmFTTHDashboard.vOperator)!;
        //        }
        //        if (vmFTTHDashboard.vRegion > 0)
        //        {
        //            customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.RegionId == vmFTTHDashboard.vRegion)!;
        //        }
        //        if (vmFTTHDashboard.vDeploymentGroup > 0)
        //        {
        //            customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.GroupDeploymentNumber == vmFTTHDashboard.vDeploymentGroup)!;
        //        }
        //        if (!string.IsNullOrWhiteSpace(vmFTTHDashboard.vCluster))
        //        {
        //            customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter, f => f.ClusterCode == vmFTTHDashboard.vCluster)!;
        //        }
        //        if (vmFTTHDashboard.vConnectedYear.HasValue && vmFTTHDashboard.vConnectedYear > 0)
        //        {
        //            int year = vmFTTHDashboard.vConnectedYear.Value;
        //            DateTime startDate = new DateTime(year, 1, 1);
        //            DateTime endDate = new DateTime(year, 12, 31);

        //            customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter,
        //                f => f.RFADate.HasValue && f.RFADate.Value >= startDate && f.RFADate.Value <= endDate)!;
        //        }
        //        if (vmFTTHDashboard.vQuarter > 0 && vmFTTHDashboard.vQuarter <= 4)
        //        {
        //            int year = vmFTTHDashboard.vConnectedYear ?? DateTime.Now.Year;
        //            DateTime quarterStart = new DateTime(year, 1 + 3 * (vmFTTHDashboard.vQuarter.Value - 1), 1);
        //            DateTime quarterEnd = quarterStart.AddMonths(3).AddDays(-1);

        //            customFilter = trxFTTHDashboardService.CombineFiltersHelper(customFilter,
        //                f => f.RFADate.HasValue && f.RFADate.Value >= quarterStart && f.RFADate.Value <= quarterEnd)!;
        //        }

        //        var trxData = (List<trxFTTHDashboard>)await trxFTTHDashboardService.GetListAsync(filter: customFilter);

        //        var grouped = trxData
        //            .Where(x => x.RFADate.HasValue)
        //            .GroupBy(x => new { x.RFADate.Value.Year, x.RFADate.Value.Month })
        //            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month);

        //        var resultList = new List<vmFTTHDashboardSummaryPercentage>();
        //        int termIndex = 1;
        //        int previousTotalHomepass = 0;
        //        int runningConnected = 0;

        //        foreach (var group in grouped)
        //        {
        //            var data = group.ToList();

        //            int add = data.Where(x => x.TenantStatusId == 1).Select(x => x.HomepassId).Distinct().Count();
        //            int reduce = data.Where(x => x.TenantStatusId == 5).Select(x => x.HomepassId).Distinct().Count();
        //            int newConnected = data.Where(x => x.TenantStatusId == 2).Select(x => x.HomepassId).Distinct().Count();
        //            int dismantle = data.Where(x => x.TenantStatusId == 3).Select(x => x.HomepassId).Distinct().Count();

        //            int currentHomepass = previousTotalHomepass;
        //            int totalHomepass = currentHomepass - reduce + add;

        //            runningConnected += newConnected - dismantle;

        //            decimal percentage = totalHomepass > 0
        //                ? ((decimal)runningConnected / totalHomepass) * 100
        //                : 0;

        //            string period = new DateTime(group.Key.Year, group.Key.Month, 1)
        //                .ToString("MMM yyyy", new CultureInfo("en-US"));

        //            resultList.Add(new vmFTTHDashboardSummaryPercentage
        //            {
        //                Term = termIndex++,
        //                Period = period,
        //                Homepass = currentHomepass,
        //                Reduce = reduce,
        //                Installed = add,
        //                TotalHomepass = totalHomepass,
        //                NewHomeConnected = newConnected,
        //                Dismantle = dismantle,
        //                TotalConnected = runningConnected,
        //                PercentageConnected = Math.Round(percentage, 2)
        //            });

        //            previousTotalHomepass = totalHomepass;
        //        }

        //        return resultList;
        //    }
        //    catch (Exception ex)
        //    {
        //        await uow.RollbackAsync();
        //        throw;
        //    }
        //}
    }
}
