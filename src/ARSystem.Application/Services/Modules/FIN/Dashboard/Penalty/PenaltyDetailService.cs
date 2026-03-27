using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.Dashboard.Penalty;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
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
    public class PenaltyDetailService(IvwDashboardPenaltyDetailService vwDashboardPenaltyDetailService) : IPenaltyDetailService
    {
        private readonly IvwDashboardPenaltyDetailService _vwDashboardPenaltyDetailService = vwDashboardPenaltyDetailService;

        public async Task<IEnumerable<vwDashboardPenaltyDetail>> GetDetailAsync(vmDashboardPenalty vmDashboardPenalty)
        {
            if (string.IsNullOrEmpty(vmDashboardPenalty.CustomerID))
                return await _vwDashboardPenaltyDetailService.GetListAsync().ConfigureAwait(false);

            return await _vwDashboardPenaltyDetailService.GetListAsync(
                filter: f => f.CustomerID == vmDashboardPenalty.CustomerID
                          && f.ReceiptDate.HasValue
                          && f.ReceiptDate.Value.Year == vmDashboardPenalty.Year
            ).ConfigureAwait(false);
        }

        public async Task<IEnumerable<vwDashboardPenaltyDetail>> GetDetailAllAsync(vmDashboardPenalty vmDashboardPenalty)
        {
            if (vmDashboardPenalty.Year == 0)
                return await _vwDashboardPenaltyDetailService.GetListAsync().ConfigureAwait(false);

            if (!string.IsNullOrEmpty(vmDashboardPenalty.CustomerID))
            {
                return await _vwDashboardPenaltyDetailService.GetListAsync(
                    filter: f => f.CustomerID == vmDashboardPenalty.CustomerID
                              && f.ReceiptDate.HasValue
                              && f.ReceiptDate.Value.Year == vmDashboardPenalty.Year
                ).ConfigureAwait(false);
            }

            return await _vwDashboardPenaltyDetailService.GetListAsync(
                filter: f => f.ReceiptDate.HasValue
                          && f.ReceiptDate.Value.Year == vmDashboardPenalty.Year
            ).ConfigureAwait(false);
        }

        public async Task<byte[]> ExportExcelAsync(vmDashboardPenalty vmDashboardPenalty)
        {
            var data = await GetDetailAsync(vmDashboardPenalty).ConfigureAwait(false);

            if (!string.IsNullOrEmpty(vmDashboardPenalty.CustomerID))
            {
                data = data.Where(x => x.CustomerID == vmDashboardPenalty.CustomerID).ToList();
            }

            if (vmDashboardPenalty.Year > 0)
            {
                data = data.Where(x => x.ReceiptDate.HasValue && x.ReceiptDate.Value.Year == vmDashboardPenalty.Year).ToList();
            }

            return GenerateExcelBytes("Penalty Detail", data);
        }

        public async Task<byte[]> ExportExcelMonthAsync(vmDashboardPenalty vmDashboardPenalty)
        {
            var data = await GetDetailAsync(vmDashboardPenalty).ConfigureAwait(false);

            if (!string.IsNullOrEmpty(vmDashboardPenalty.CustomerID))
            {
                data = data.Where(x => x.CustomerID == vmDashboardPenalty.CustomerID).ToList();
            }

            if (vmDashboardPenalty.Year > 0)
            {
                data = data.Where(x => x.ReceiptDate.HasValue && x.ReceiptDate.Value.Year == vmDashboardPenalty.Year).ToList();
            }

            return GenerateExcelBytes("Summary Detail Per-Month", data);
        }

        private static byte[] GenerateExcelBytes(string sheetName, IEnumerable<vwDashboardPenaltyDetail> data)
        {
            var dt = new DataTable();
            dt.Columns.Add("Invoice Header");
            dt.Columns.Add("Company");
            dt.Columns.Add("Customer");
            dt.Columns.Add("Receipt Date");
            dt.Columns.Add("DueDate");
            dt.Columns.Add("Aging");
            dt.Columns.Add("DPP Amount");
            dt.Columns.Add("% Max Penalty");
            dt.Columns.Add("Penalty Amount");
            dt.Columns.Add("% Penalty to DPP");
            dt.Columns.Add("% Penalty to All Invoice");
            dt.Columns.Add("Status");

            foreach (var item in data)
            {
                var row = dt.NewRow();
                row["Invoice Header"] = item.InvoiceNumber;
                row["Company"] = item.Company;
                row["Customer"] = item.CustomerID;
                row["Receipt Date"] = item.ReceiptDate?.ToString("dd-MMM-yyyy");
                row["DueDate"] = item.DueDate?.ToString("dd-MMM-yyyy");
                row["Aging"] = item.Aging;
                row["DPP Amount"] = item.DPP ?? 0;
                row["% Max Penalty"] = item.MaxPercentagePenaltyToDPP ?? 0;
                row["Penalty Amount"] = item.PenaltyAmount ?? 0;
                row["% Penalty to DPP"] = (item.Percentage ?? 0).ToString("F2");
                row["% Penalty to All Invoice"] = (item.PercentageAll ?? 0).ToString("F2");
                row["Status"] = item.Status;
                dt.Rows.Add(row);
            }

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
    }
}
