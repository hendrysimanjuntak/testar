using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.ReconcileTelkom;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem.Views;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FTTH.ReconcileTelkom;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Linq.Expressions;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.FTTH.ReconcileTelkom
{
    public class ReconcileTelkomDetailService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IReconcileTelkomDetailService
    {
        private readonly CurrentUser _user = applicationContext.User;

        public async Task<IEnumerable<vwFTTHReconGridDetail>> DetailSummary(vmReconTelkom vmReconTelkom)
        {
            using var uow = unitOfWorkFactory.Create();

            var detailViewService = serviceProvider
                .GetRequiredService<IvwFTTHReconGridDetailService>();

            if (vmReconTelkom.ID == 0)
                return Enumerable.Empty<vwFTTHReconGridDetail>();

            Expression<Func<vwFTTHReconGridDetail, bool>> filter =
                x => x.HeaderID == vmReconTelkom.ID;

            var result = await detailViewService.GetListAsync(uow, filter: filter);

            return result ?? Enumerable.Empty<vwFTTHReconGridDetail>();
        }

        public async Task<byte[]> ExportExcel(vmReconTelkom vmReconTelkom)
        {
            var data = await DetailSummary(vmReconTelkom);

            var dt = new DataTable();
            dt.Columns.Add("Document Number");
            dt.Columns.Add("SONumber");
            dt.Columns.Add("Site ID Customer");
            dt.Columns.Add("Site Name Customer");
            dt.Columns.Add("Siro");
            dt.Columns.Add("Term");
            dt.Columns.Add("Start Invoice Date");
            dt.Columns.Add("End Invoice Date");
            dt.Columns.Add("Start Lease Date");
            dt.Columns.Add("End Lease Date");
            dt.Columns.Add("Base Lease Date");
            dt.Columns.Add("Service Price");
            dt.Columns.Add("Inflation Amount");
            dt.Columns.Add("Additional Amount");
            dt.Columns.Add("Amount");

            foreach (var item in data)
            {
                var row = dt.NewRow();
                row["Document Number"] = item.DocumentNumber ?? "";
                row["SONumber"] = item.SONumber ?? "";
                row["Site ID Customer"] = item.SiteIDCustomer ?? "";
                row["Site Name Customer"] = item.SiteNameCustomer ?? "";
                row["Siro"] = item.Siro;
                row["Term"] = item.Term?.ToString() ?? "";
                row["Start Invoice Date"] = item.StartInvoiceDate?.ToString("yyyy-MM-dd") ?? "";
                row["End Invoice Date"] = item.EndInvoiceDate?.ToString("yyyy-MM-dd") ?? "";
                row["Start Lease Date"] = item.StartLeaseDate?.ToString("yyyy-MM-dd") ?? "";
                row["End Lease Date"] = item.EndLeaseDate?.ToString("yyyy-MM-dd") ?? "";
                row["Base Lease Date"] = item.BaseLeaseDate?.ToString("yyyy-MM-dd") ?? "";
                row["Service Price"] = item.ServicePrice ?? 0;
                row["Inflation Amount"] = item.InflationAmount ?? 0;
                row["Additional Amount"] = item.AdditionalAmount ?? 0;
                row["Amount"] = item.Amount ?? 0;
                dt.Rows.Add(row);
            }

            return GenerateExcelBytes("Recon Detail", dt);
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

    }
}
