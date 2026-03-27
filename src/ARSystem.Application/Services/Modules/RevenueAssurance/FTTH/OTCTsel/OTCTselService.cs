using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.OTCTsel;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FTTH.OTCHCXL;
using ARSystem.Domain.Models.ViewModels.FTTH.OTCTsel;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Linq.Expressions;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.FTTH.OTCTsel
{
    public class OTCTselService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IOTCTselService
    {
        private readonly CurrentUser _user = applicationContext.User;

        public async Task<IEnumerable<vwFTTHOTCTselHeader>> Summary(vmFTTHOTCTSel vmFTTHOTCTSel)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var vwRAFTTHOTCHeaderService = serviceProvider.GetRequiredService<IvwFTTHOTCTselHeaderService>();
                Expression<Func<vwFTTHOTCTselHeader, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(vmFTTHOTCTSel.RequestNumber))
                {
                    customFilter = vwRAFTTHOTCHeaderService.CombineFiltersHelper(customFilter,f => f.RequestNumber.Contains(vmFTTHOTCTSel.RequestNumber));
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHOTCTSel.Status) && !vmFTTHOTCTSel.Status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
                {
                    customFilter = vwRAFTTHOTCHeaderService.CombineFiltersHelper(customFilter, f => f.Status == vmFTTHOTCTSel.Status);
                }
                if (vmFTTHOTCTSel.SubmittedStartDate.HasValue || vmFTTHOTCTSel.SubmittedEndDate.HasValue)
                {
                    var start = vmFTTHOTCTSel.SubmittedStartDate?.Date ?? DateTime.MinValue;
                    var end = vmFTTHOTCTSel.SubmittedEndDate?.Date ?? DateTime.MaxValue;

                    customFilter = vwRAFTTHOTCHeaderService.CombineFiltersHelper(
                        customFilter,
                        f => f.SubmittedDate >= start &&
                             f.SubmittedDate <= end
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

        public async Task<IEnumerable<vwFTTHOTCTselLog>> GetLog(vmGetLogByHeaderID vm)
        {
            var uow = unitOfWorkFactory.Create();

            try
            {
                var service = serviceProvider.GetRequiredService<IvwFTTHOTCTselLogService>();

                Expression<Func<vwFTTHOTCTselLog, bool>>? filter = null;

                if (vm.HeaderID > 0)
                {
                    filter = service.CombineFiltersHelper(
                        filter,
                        f => f.HeaderID == vm.HeaderID
                    );
                }

                return (await service.GetListAsync(filter: filter))
                    .OrderByDescending(x => x.ActivityDate)
                    .ToList();
            }
            catch
            {
                await uow.RollbackAsync();
                throw;
            }
        }

        public async Task<byte[]> ExportExcel(vmFTTHOTCTSel vmFTTHOTCTSel)
        {
            var data = await Summary(vmFTTHOTCTSel);

            var dt = new DataTable();

            dt.Columns.Add("Status");
            dt.Columns.Add("Request Number");
            dt.Columns.Add("Company Invoice");
            dt.Columns.Add("Total SONumber");
            dt.Columns.Add("Submitted Date");
            dt.Columns.Add("Submitted By");

            foreach (var item in data)
            {
                var row = dt.NewRow();

                row["Status"] = item.Status ?? "";
                row["Request Number"] = item.RequestNumber ?? "";
                row["Company Invoice"] = item.CompanyInvoice ?? "";
                row["Total SONumber"] = item.TotalSONumber ?? "";
                row["Submitted Date"] = item.SubmittedDate.ToString("dd-MMM-yyyy") ?? "";
                row["Submitted By"] = item.SubmittedBy ?? "";

                dt.Rows.Add(row);
            }

            return GenerateExcelBytes("OTC TSEL Preview", dt);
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
                if (string.IsNullOrWhiteSpace(vmDeletePO.PONumber))
                    throw new Exception("PO Number is required");

                var trxRAFTTHOTCHCXLService =
                    serviceProvider.GetRequiredService<ItrxRAFTTHOTCHCXLService>();

                var exists = await trxRAFTTHOTCHCXLService.GetCountAsync(
                    uow,
                    x => x.PONumber == vmDeletePO.PONumber
                );

                if (exists == 0)
                    throw new Exception("PO data not found");

                await trxRAFTTHOTCHCXLService.DeleteByFilterAsync(
                    uow,
                    x => x.PONumber == vmDeletePO.PONumber
                );

                await uow.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await uow.RollbackAsync();
                throw;
            }
        }


    }
}
