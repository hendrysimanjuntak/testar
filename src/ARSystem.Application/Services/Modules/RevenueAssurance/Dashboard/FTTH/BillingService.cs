using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.Dashboard.FTTH;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.Dashboard.FTTH;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Linq.Expressions;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.Dashboard.FTTH
{
    public class BillingService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IBillingService
    {
        public async Task<IEnumerable<vmFTTHDashboardStatistic>> Statistic(vmFTTHDashboardBilling vmFTTHDashboardBilling)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                List<trxFTTHDashboardBilling> trxFTTHDashboardBilling = new();

                var trxFTTHDashboardBillingService = serviceProvider.GetRequiredService<ItrxFTTHDashboardBillingService>();
                Expression<Func<trxFTTHDashboardBilling, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(vmFTTHDashboardBilling.vOperator))
                {
                    customFilter = trxFTTHDashboardBillingService.CombineFiltersHelper(customFilter, f => f.CustomerId == vmFTTHDashboardBilling.vOperator)!;
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHDashboardBilling.vStartPeriod) && !string.IsNullOrWhiteSpace(vmFTTHDashboardBilling.vEndPeriod))
                {
                    if (DateTime.TryParseExact(vmFTTHDashboardBilling.vStartPeriod, "MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startPeriod)
                        && DateTime.TryParseExact(vmFTTHDashboardBilling.vEndPeriod, "MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endPeriod))
                    {
                        DateTime startDate = new DateTime(startPeriod.Year, startPeriod.Month, 1);
                        DateTime endDate = new DateTime(endPeriod.Year, endPeriod.Month, DateTime.DaysInMonth(endPeriod.Year, endPeriod.Month));

                        customFilter = trxFTTHDashboardBillingService.CombineFiltersHelper(customFilter,
                            f => f.StartInvoiceDate.HasValue && f.EndInvoiceDate.HasValue &&
                                 f.StartInvoiceDate.Value >= startDate && f.EndInvoiceDate.Value <= endDate)!;
                    }
                }

                trxFTTHDashboardBilling = (List<trxFTTHDashboardBilling>)await trxFTTHDashboardBillingService.GetListAsync(filter: customFilter);

                var mrc = trxFTTHDashboardBilling.Where(x => x.Tier1Amount.HasValue || x.Tier2Amount.HasValue)
                    .GroupBy(x => new { x.RFAYear, x.RFAMonth })
                    .Select(g => g.OrderBy(x => x.RFAMonth).First())
                    .Sum(x => (x.Tier1Amount ?? 0) + (x.Tier2Amount ?? 0));


                var otc = trxFTTHDashboardBilling.Where(x => x.ApprovalStatus == "Approved").Select(x => x.HomepassId).ToList();

                var rfsHomepass = trxFTTHDashboardBilling.Select(x => x.HomepassId).ToList();
                var hcInstallation = trxFTTHDashboardBilling.Where(x => x.TenantStatusId == 2).Select(x => x.HomepassId).ToList();
                var hcUninstallation = trxFTTHDashboardBilling.Where(x => x.TenantStatusId == 3).Select(x => x.HomepassId).ToList();
                var percentage = rfsHomepass.Count() > 0 ? (hcInstallation.Count() * 100 / rfsHomepass.Count()) : 0;

                var otcCount = otc.Count() * 700_000m;

                var result = new vmFTTHDashboardStatistic
                {
                    MRC = Math.Round(mrc / 1_000_000, 2),
                    OTC = Math.Round(otcCount / 1_000_000, 2),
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
        public async Task<IEnumerable<vmFTTHDashboardSummaryBilling>> Summary(vmFTTHDashboardBilling vmFTTHDashboardBilling)
        {
            using var uow = unitOfWorkFactory.Create();

            try
            {
                List<trxFTTHDashboardBilling> trxFTTHDashboardBilling = new();

                var trxFTTHDashboardBillingService = serviceProvider.GetRequiredService<ItrxFTTHDashboardBillingService>();
                Expression<Func<trxFTTHDashboardBilling, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(vmFTTHDashboardBilling.vOperator))
                {
                    customFilter = trxFTTHDashboardBillingService.CombineFiltersHelper(customFilter, f => f.CustomerId == vmFTTHDashboardBilling.vOperator)!;
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHDashboardBilling.vStartPeriod) && !string.IsNullOrWhiteSpace(vmFTTHDashboardBilling.vEndPeriod))
                {
                    if (DateTime.TryParseExact(vmFTTHDashboardBilling.vStartPeriod, "MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startPeriod)
                        && DateTime.TryParseExact(vmFTTHDashboardBilling.vEndPeriod, "MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endPeriod))
                    {
                        DateTime startDate = new DateTime(startPeriod.Year, startPeriod.Month, 1);
                        DateTime endDate = new DateTime(endPeriod.Year, endPeriod.Month, DateTime.DaysInMonth(endPeriod.Year, endPeriod.Month));

                        customFilter = trxFTTHDashboardBillingService.CombineFiltersHelper(customFilter,
                            f => f.StartInvoiceDate.HasValue && f.EndInvoiceDate.HasValue &&
                                 f.StartInvoiceDate.Value >= startDate && f.EndInvoiceDate.Value <= endDate)!;
                    }
                }

                trxFTTHDashboardBilling = (List<trxFTTHDashboardBilling>)await trxFTTHDashboardBillingService.GetListAsync(filter: customFilter);

                var summaryList = trxFTTHDashboardBilling
                    .GroupBy(x => x.CustomerId)
                    .Select(g =>
                    {
                        var done = g.Select(x => x.HomepassId).Count();
                        var submit = g.Count(x => x.ApprovalStatus == "Approved");
                        var waiting = g.Count(x => x.ApprovalStatus == "Waiting Approval");
                        var reject = g.Count(x => x.ApprovalStatus == "Rejected");
                        var total = submit + waiting + reject;

                        return new vmFTTHDashboardSummaryBilling
                        {
                            Customer = g.Key,
                            HomepassDone = done,
                            HomeconnectedSubmit = submit,
                            HomeconnectedWaiting = waiting,
                            HomeconnectedReject = reject,
                            Total = total,
                            Percentage = total / done * 100
                        };
                    })
                    .ToList();
                
                        var totalDone = summaryList.Sum(x => x.HomepassDone);
                        var totalSubmit = summaryList.Sum(x => x.HomeconnectedSubmit);
                        var totalWaiting = summaryList.Sum(x => x.HomeconnectedWaiting);
                        var totalReject = summaryList.Sum(x => x.HomeconnectedReject);
                        var totalAll = totalSubmit + totalWaiting + totalReject;

                        summaryList.Add(new vmFTTHDashboardSummaryBilling
                        {
                            Customer = "Total",
                            HomepassDone = totalDone,
                            HomeconnectedSubmit = totalSubmit,
                            HomeconnectedWaiting = totalWaiting,
                            HomeconnectedReject = totalReject,
                            Total = totalAll,
                            Percentage = totalAll > 0 ? Math.Round((decimal)totalSubmit / totalAll * 100) : 0
                        });

                        return summaryList;
            }
            catch (Exception)
            {
                await uow.RollbackAsync();
                throw;
            }
        }
        public async Task<IEnumerable<vmFTTHDashboardSummaryBillingAmount>> SummaryAmount(vmFTTHDashboardBilling vmFTTHDashboardBilling)
        {
            using var uow = unitOfWorkFactory.Create();

            try
            {
                List<trxFTTHDashboardBilling> trxFTTHDashboardBilling = new();

                var trxFTTHDashboardBillingService = serviceProvider.GetRequiredService<ItrxFTTHDashboardBillingService>();
                Expression<Func<trxFTTHDashboardBilling, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(vmFTTHDashboardBilling.vOperator))
                {
                    customFilter = trxFTTHDashboardBillingService.CombineFiltersHelper(customFilter, f => f.CustomerId == vmFTTHDashboardBilling.vOperator)!;
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHDashboardBilling.vStartPeriod) && !string.IsNullOrWhiteSpace(vmFTTHDashboardBilling.vEndPeriod))
                {
                    if (DateTime.TryParseExact(vmFTTHDashboardBilling.vStartPeriod, "MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startPeriod)
                        && DateTime.TryParseExact(vmFTTHDashboardBilling.vEndPeriod, "MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endPeriod))
                    {
                        DateTime startDate = new DateTime(startPeriod.Year, startPeriod.Month, 1);
                        DateTime endDate = new DateTime(endPeriod.Year, endPeriod.Month, DateTime.DaysInMonth(endPeriod.Year, endPeriod.Month));

                        customFilter = trxFTTHDashboardBillingService.CombineFiltersHelper(customFilter,
                            f => f.StartInvoiceDate.HasValue && f.EndInvoiceDate.HasValue &&
                                 f.StartInvoiceDate.Value >= startDate && f.EndInvoiceDate.Value <= endDate)!;
                    }
                }

                trxFTTHDashboardBilling = (List<trxFTTHDashboardBilling>)await trxFTTHDashboardBillingService.GetListAsync(filter: customFilter);

                var summaryList = trxFTTHDashboardBilling
                    .GroupBy(x => x.CustomerId)
                    .Select(g =>
                    {
                        var done = g.Select(x => x.HomepassId).Count();
                        var submit = g.Count(x => x.ApprovalStatus == "Approved");
                        var waiting = g.Count(x => x.ApprovalStatus == "Waiting Approval");
                        var reject = g.Count(x => x.ApprovalStatus == "Rejected");
                        var total = submit + waiting + reject;

                        return new vmFTTHDashboardSummaryBillingAmount
                        {
                            Customer = g.Key,
                            HomepassDone = done * 700000,
                            HomeconnectedSubmit = submit * 700000,
                            HomeconnectedWaiting = waiting * 700000,
                            HomeconnectedReject = reject * 700000,
                            Total = total * 700000,
                            Percentage = total / done * 100
                        };
                    })
                    .ToList();

                var totalDone = summaryList.Sum(x => x.HomepassDone);
                var totalSubmit = summaryList.Sum(x => x.HomeconnectedSubmit);
                var totalWaiting = summaryList.Sum(x => x.HomeconnectedWaiting);
                var totalReject = summaryList.Sum(x => x.HomeconnectedReject);
                var totalAll = totalSubmit + totalWaiting + totalReject;

                summaryList.Add(new vmFTTHDashboardSummaryBillingAmount
                {
                    Customer = "Total",
                    HomepassDone = totalDone,
                    HomeconnectedSubmit = totalSubmit,
                    HomeconnectedWaiting = totalWaiting,
                    HomeconnectedReject = totalReject,
                    Total = totalAll,
                    Percentage = totalAll > 0 ? Math.Round((decimal)totalSubmit / totalAll * 100, 2) : 0
                });

                return summaryList;
            }
            catch (Exception)
            {
                await uow.RollbackAsync();
                throw;
            }
        }
    }
}
