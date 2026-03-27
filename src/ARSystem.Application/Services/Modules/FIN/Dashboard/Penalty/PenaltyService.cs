using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.Dashboard.Penalty;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.FIN.StopAccrue;
using ARSystem.Domain.Models.ViewModels.Dashboard.ARD;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Linq.Expressions;


namespace ARSystem.Application.Services.Modules.RevenueAssurance.Dashboard.FTTH
{
    public class PenaltyService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IPenaltyService
    {
        public async Task<IEnumerable<vwPenaltyOperator>> Summary(vmDashboardPenalty vmDashboardPenalty)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var vwPenaltyOperatorService = serviceProvider.GetRequiredService<IvwPenaltyOperatorService>();
                Expression<Func<vwPenaltyOperator, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(vmDashboardPenalty.OperatorId))
                {
                    customFilter = vwPenaltyOperatorService.CombineFiltersHelper(customFilter, f => f.OperatorID == vmDashboardPenalty.OperatorId);
                }
                if (!string.IsNullOrWhiteSpace(vmDashboardPenalty.StatusID))
                {
                    customFilter = vwPenaltyOperatorService.CombineFiltersHelper(customFilter, f => f.StatusID == vmDashboardPenalty.StatusID);
                }
                if (vmDashboardPenalty.Year > 0)
                {
                    customFilter = vwPenaltyOperatorService.CombineFiltersHelper(customFilter, f => f.Year == vmDashboardPenalty.Year);
                }

                var result = await vwPenaltyOperatorService.GetListAsync(filter: customFilter);
                return result;
            }
            catch (Exception)
            {
                await uow.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<vwPenaltyOperatorMonth>> SummaryMonth(vmDashboardPenalty vmDashboardPenalty)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var vwPenaltyOperatorMonthService = serviceProvider.GetRequiredService<IvwPenaltyOperatorMonthService>();
                Expression<Func<vwPenaltyOperatorMonth, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(vmDashboardPenalty.OperatorId))
                {
                    customFilter = vwPenaltyOperatorMonthService.CombineFiltersHelper(customFilter, f => f.CustomerID == vmDashboardPenalty.OperatorId);
                }
                if (!string.IsNullOrWhiteSpace(vmDashboardPenalty.StatusID))
                {
                    customFilter = vwPenaltyOperatorMonthService.CombineFiltersHelper(customFilter, f => f.StatusID == vmDashboardPenalty.StatusID);
                }
                if (vmDashboardPenalty.Year > 0)
                {
                    customFilter = vwPenaltyOperatorMonthService.CombineFiltersHelper(customFilter, f => f.Year == vmDashboardPenalty.Year);
                }

                var result = await vwPenaltyOperatorMonthService.GetListAsync(filter: customFilter);

                var summaryPerMonth = result
                    .GroupBy(r => r.Month)
                    .Select(g => new
                    {
                        Month = g.Key,
                        TotalDpp = g.Sum(x => x.TotalDPP ?? 0),
                        TotalPenalty = g.Sum(x => x.PenaltyKeterlambatan ?? 0),
                        TotalPercentage = g.Sum(x => x.Percentage ?? 0),
                        TotalPercentageAll = g.Sum(x => x.PercentageAll ?? 0)
                    })
                    .OrderBy(x => x.Month)
                    .ToList();

                return result;
            }
            catch (Exception)
            {
                await uow.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<vwPenaltyOperator>> Chart(vmDashboardPenalty vmDashboardPenalty)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var vwPenaltyOperatorService = serviceProvider.GetRequiredService<IvwPenaltyOperatorService>();
                Expression<Func<vwPenaltyOperator, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(vmDashboardPenalty.OperatorId))
                {
                    customFilter = vwPenaltyOperatorService.CombineFiltersHelper(customFilter, f => f.CustomerID == vmDashboardPenalty.OperatorId);
                }
                if (!string.IsNullOrWhiteSpace(vmDashboardPenalty.StatusID))
                {
                    customFilter = vwPenaltyOperatorService.CombineFiltersHelper(customFilter, f => f.StatusID == vmDashboardPenalty.StatusID);
                }
                if (vmDashboardPenalty.Year > 0)
                {
                    customFilter = vwPenaltyOperatorService.CombineFiltersHelper(customFilter, f => f.Year == vmDashboardPenalty.Year);
                }

                var result = await vwPenaltyOperatorService.GetListAsync(filter: customFilter);
                return result;
            }
            catch (Exception)
            {
                await uow.RollbackAsync();
                throw;
            }
        }


        public async Task<IEnumerable<vwPenaltyOperator>> SummaryDetail(vmDashboardPenalty vmDashboardPenalty)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var vwPenaltyOperatorService = serviceProvider.GetRequiredService<IvwPenaltyOperatorService>();
                Expression<Func<vwPenaltyOperator, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(vmDashboardPenalty.OperatorId))
                {
                    customFilter = vwPenaltyOperatorService.CombineFiltersHelper(customFilter, f => f.CustomerID == vmDashboardPenalty.OperatorId);
                }
                if (!string.IsNullOrWhiteSpace(vmDashboardPenalty.StatusID))
                {
                    customFilter = vwPenaltyOperatorService.CombineFiltersHelper(customFilter, f => f.StatusID == vmDashboardPenalty.StatusID);
                }
                if (vmDashboardPenalty.Year > 0)
                {
                    customFilter = vwPenaltyOperatorService.CombineFiltersHelper(customFilter, f => f.Year == vmDashboardPenalty.Year);
                }

                var result = await vwPenaltyOperatorService.GetListAsync(filter: customFilter);
                return result;
            }
            catch (Exception)
            {
                await uow.RollbackAsync();
                throw;
            }
        }

        public async Task<byte[]> ExportSummaryExcel(vmDashboardPenalty vmDashboardPenalty)
        {
            var data = await Summary(vmDashboardPenalty);

            var dt = new DataTable();
            dt.Columns.Add("Operator");
            dt.Columns.Add("DPP (Before Tax)");
            dt.Columns.Add("Penalty Keterlambatan");
            dt.Columns.Add("% Penalty");
            dt.Columns.Add("% All Invoice");

            foreach (var item in data)
            {
                var row = dt.NewRow();
                row["Operator"] = item.OperatorID;
                row["DPP (Before Tax)"] = item.Dpp ?? 0;
                row["Penalty Keterlambatan"] = item.PenaltyKeterlambatan ?? 0;
                row["% Penalty"] = (item.Percentage ?? 0).ToString("F2");
                row["% All Invoice"] = (item.PercentageAll ?? 0).ToString("F2");
                dt.Rows.Add(row);
            }

            return GenerateExcelBytes("Summary Penalty", dt);
        }

        public async Task<byte[]> ExportSummaryMonthExcel(vmDashboardPenalty vmDashboardPenalty)
        {
            var data = await SummaryMonth(vmDashboardPenalty);

            var dt = new DataTable();
            dt.Columns.Add("Month Group");
            dt.Columns.Add("DPP (Before Tax)");
            dt.Columns.Add("Penalty Keterlambatan");
            dt.Columns.Add("% Penalty");
            dt.Columns.Add("% All Invoice");

            foreach (var item in data)
            {
                var row = dt.NewRow();
                row["Month Group"] = GetMonthName(item.Month);
                row["DPP (Before Tax)"] = item.TotalDPP ?? 0;
                row["Penalty Keterlambatan"] = item.PenaltyKeterlambatan ?? 0;
                row["% Penalty"] = (item.Percentage ?? 0).ToString("F2");
                row["% All Invoice"] = (item.PercentageAll ?? 0).ToString("F2");
                dt.Rows.Add(row);
            }

            return GenerateExcelBytes("Summary Detail Per-Month", dt);
        }

        private byte[] GenerateExcelBytes(string sheetName, DataTable dt)
        {
            using (var workbook = new XLWorkbook())
            {
                workbook.Worksheets.Add(dt, sheetName);
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }

        private string GetMonthName(int month)
        {
            return new DateTime(2000, month, 1).ToString("MMMM", new System.Globalization.CultureInfo("id-ID"));
        }

    }
}
