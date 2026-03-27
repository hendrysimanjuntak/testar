using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.OTXHCXL;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FTTH.OTCHCXL;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Linq.Expressions;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.FTTH.OTCHCXL
{
    public class OTCHCXLService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IOTCHCXLService
    {
        private readonly CurrentUser _user = applicationContext.User;

        public async Task<IEnumerable<vwRAFTTHOTCHeader>> Summary(vmFTTHOTCHXCL vmFTTHOTCHXCL)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var vwRAFTTHOTCHeaderService = serviceProvider.GetRequiredService<IvwRAFTTHOTCHeaderService>();
                Expression<Func<vwRAFTTHOTCHeader, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(vmFTTHOTCHXCL.PONumber))
                {
                    customFilter = vwRAFTTHOTCHeaderService.CombineFiltersHelper(customFilter, f => f.PONumber == vmFTTHOTCHXCL.PONumber);
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHOTCHXCL.POStatus) && !vmFTTHOTCHXCL.POStatus.Equals("ALL", StringComparison.OrdinalIgnoreCase))
                {
                    customFilter = vwRAFTTHOTCHeaderService.CombineFiltersHelper(customFilter, f => f.StatusDescription == vmFTTHOTCHXCL.POStatus);
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHOTCHXCL.Category) && !vmFTTHOTCHXCL.Category.Equals("ALL", StringComparison.OrdinalIgnoreCase))
                {
                    customFilter = vwRAFTTHOTCHeaderService.CombineFiltersHelper(customFilter, f => f.ReturnCategory == vmFTTHOTCHXCL.Category);
                }
                if (vmFTTHOTCHXCL.InvoiceStartDate.HasValue || vmFTTHOTCHXCL.InvoiceEndDate.HasValue)
                {
                    var start = vmFTTHOTCHXCL.InvoiceStartDate?.Date ?? DateTime.MinValue;
                    var end = vmFTTHOTCHXCL.InvoiceEndDate?.Date ?? DateTime.MaxValue;

                    customFilter = vwRAFTTHOTCHeaderService.CombineFiltersHelper(
                        customFilter,
                        f =>
                            f.StartInvoiceDate.HasValue &&
                            f.EndInvoiceDate.HasValue &&
                            f.StartInvoiceDate.Value.Date <= end &&
                            f.EndInvoiceDate.Value.Date >= start
                    );
                }

                if (vmFTTHOTCHXCL.PODate.HasValue)
                {
                    var start = vmFTTHOTCHXCL.PODate.Value.Date;
                    var end = start.AddDays(1);

                    customFilter = vwRAFTTHOTCHeaderService.CombineFiltersHelper(
                        customFilter,
                        f => f.PODate >= start &&
                             f.PODate < end
                    );
                }

                var result = await vwRAFTTHOTCHeaderService.GetListAsync(filter: customFilter);
                return result;
            }
            catch (Exception)
            {
                await uow.RollbackAsync();
                throw;
            }
        }


        public async Task<byte[]> ExportExcel(vmFTTHOTCHXCL vmFTTHOTCHXCL)
        {
            var data = await Summary(vmFTTHOTCHXCL);

            var dt = new DataTable();
            dt.Columns.Add("PO Status");
            dt.Columns.Add("PO Number");
            dt.Columns.Add("Total Homepass");
            dt.Columns.Add("Total Connected");
            dt.Columns.Add("Total Dismantle");
            dt.Columns.Add("Total Homepass");
            dt.Columns.Add("Start Invoice Date");
            dt.Columns.Add("End Invoice Date");
            dt.Columns.Add("Total Amount");
            dt.Columns.Add("Connected Price");
            dt.Columns.Add("Dismantle Price");
            dt.Columns.Add("Submit PO Date");
            dt.Columns.Add("Category");
            dt.Columns.Add("Remarks");

            foreach (var item in data)
            {
                var row = dt.NewRow();
                row["PO Status"] = item.StatusDescription ?? "";
                row["PO Number"] = item.PONumber ?? "";
                row["Total Homepass"] = item.TotalHomepass;
                row["Total Connected"] = item.TotalConnected;
                row["Total Dismantle"] = item.TotalDismantled;
                row["Start Invoice Date"] = item.StartInvoiceDate?.ToString("dd-MMM-yyyy") ?? "";
                row["End Invoice Date"] = item.EndInvoiceDate?.ToString("dd-MMM-yyyy") ?? "";
                row["Total Amount"] = item.TotalAmount ?? 0;
                row["Connected Price"] = item.TotalConnectedPrice ?? 0;
                row["Dismantle Price"] = item.TotalDismantledPrice ?? 0;
                row["Submit PO Date"] = item.PODate?.ToString("dd-MMM-yyyy") ?? "";
                row["Category"] = item.ReturnCategory ?? "";
                row["Remarks"] = item.ReturnRemark ?? "";

                dt.Rows.Add(row);
            }


            return GenerateExcelBytes("Detail Document Verification", dt);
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

        public async Task<bool> DeletePO(vmDeletePO vmDeletePO)
        {
            var uow = unitOfWorkFactory.Create();

            try
            {
                var headerSvc = serviceProvider.GetRequiredService<ItrxRAFTTHOTCHCXLService>();
                var detailSvc = serviceProvider.GetRequiredService<ItrxRAFTTHOTCHCXLDetailService>();

                var exists = await headerSvc.GetCountAsync(uow, x => x.ID == vmDeletePO.ID);

                if (exists == 0)
                    throw new Exception("PO data not found");

                await headerSvc.DeleteByFilterAsync(uow, x => x.ID == vmDeletePO.ID);
                await detailSvc.DeleteByFilterAsync(uow, x => x.HeaderID == vmDeletePO.ID);

                await uow.CommitAsync();
                return true;
            }
            catch
            {
                await uow.RollbackAsync();
                throw;
            }
        }
    }
}