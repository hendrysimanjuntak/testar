using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.MRCXL;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FTTH.MRCXL;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Linq.Expressions;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.FTTH.MRCXL
{
    public class MRCXLService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IMRCXLService
    {
        private readonly CurrentUser _user = applicationContext.User;

        public async Task<IEnumerable<vwRAFTTHRTIData>> Summary(vmMRCXL vm)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var service = serviceProvider
                    .GetRequiredService<IvwRAFTTHRTIDataService>();

                Expression<Func<vwRAFTTHRTIData, bool>>? filter = null;
                if (!string.IsNullOrWhiteSpace(vm.SONumber))
                {
                    filter = service.CombineFiltersHelper(
                        filter,
                        f => f.SONumber == vm.SONumber
                    );
                }

                if (vm.StatusID > 0)
                {
                    string statusId = vm.StatusID.ToString();

                    filter = service.CombineFiltersHelper(
                        filter,
                        f => f.StatusId == statusId
                    );
                }

                if (vm.InvoiceStartDate.HasValue || vm.InvoiceEndDate.HasValue)
                {
                    var start = vm.InvoiceStartDate?.Date ?? DateTime.MinValue;
                    var end = vm.InvoiceEndDate?.Date ?? DateTime.MaxValue;

                    var data = await service.GetListAsync(filter: filter);

                    var filtered = data.Where(f =>
                        !string.IsNullOrEmpty(f.StartInvoiceDate) &&
                        !string.IsNullOrEmpty(f.EndInvoiceDate) &&
                        DateTime.Parse(f.StartInvoiceDate) <= end &&
                        DateTime.Parse(f.EndInvoiceDate) >= start
                    );

                    return filtered;
                }


                var result = await service.GetListAsync(filter: filter);
                return result;
            }
            catch
            {
                await uow.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<vwRAFTTHRTIDataDetailHomepass>> HomepassDetail(vmMRCXL vm)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var service = serviceProvider
                    .GetRequiredService<IvwRAFTTHRTIDataDetailHomepassService>();

                Expression<Func<vwRAFTTHRTIDataDetailHomepass, bool>>? filter = null;

                if (!string.IsNullOrWhiteSpace(vm.SONumber))
                {
                    filter = service.CombineFiltersHelper(
                        filter,
                        f => f.SONumber == vm.SONumber
                    );
                }

                var result = await service.GetListAsync(filter, orderBy: q => q.OrderBy(x => x.Id));

                return result;
            }
            catch
            {
                await uow.RollbackAsync();
                throw;
            }
        }


        public async Task<byte[]> ExportExcel(vmMRCXL vmMRCXL)
        {
            var data = await Summary(vmMRCXL);
            var dt = new DataTable();
            dt.Columns.Add("Status");
            dt.Columns.Add("SO Number");
            dt.Columns.Add("Deployment Batch");
            dt.Columns.Add("Term");
            dt.Columns.Add("Total Cluster");
            dt.Columns.Add("Total Homepass");
            dt.Columns.Add("Total Home Connected");
            dt.Columns.Add("Start Invoice Date");
            dt.Columns.Add("End Invoice Date");
            dt.Columns.Add("Start Lease Date");
            dt.Columns.Add("End Lease Date");
            dt.Columns.Add("Minimum Commitment");
            dt.Columns.Add("% Home Connected");
            dt.Columns.Add("Tiering 2 Limit");
            dt.Columns.Add("Tiering 1 (%)");
            dt.Columns.Add("Tiering 2 (%)");
            dt.Columns.Add("Tiering 1 Amount");
            dt.Columns.Add("Tiering 2 Amount");
            dt.Columns.Add("Total Amount");
            dt.Columns.Add("Submit Date");
            dt.Columns.Add("Return Category");
            dt.Columns.Add("Remarks");


            foreach (var item in data)
            {
                var row = dt.NewRow();
                row["Status"] = item.StatusDescription;
                row["SO Number"] = item.SONumber;
                row["Deployment Batch"] = item.DeploymentBatch;
                row["Term"] = item.Term;
                row["Total Cluster"] = item.TotalCluster;
                row["Total Homepass"] = item.TotalHomepass;
                row["Total Home Connected"] = item.TotalConnected;
                row["Start Invoice Date"] = item.StartInvoiceDate;
                row["End Invoice Date"] = item.EndInvoiceDate;
                row["Start Lease Date"] = item.StartLeaseDate;
                row["End Lease Date"] = item.EndLeaseDate;
                row["Minimum Commitment"] = item.MinimumCommitment;
                row["% Home Connected"] = item.PercentageHomeConnected;
                row["Tiering 2 Limit"] = item.Tiering2Limit;
                row["Tiering 1 (%)"] = item.Tiering1;
                row["Tiering 2 (%)"] = item.Tiering2;
                row["Tiering 1 Amount"] = item.Tiering1Amount;
                row["Tiering 2 Amount"] = item.Tiering2Amount;
                row["Total Amount"] = item.TotalAmount;
                row["Submit Date"] = item.SubmitDate;
                row["Return Category"] = item.ReturnCategory;
                row["Remarks"] = item.Remarks;
                dt.Rows.Add(row);
            }


            return GenerateExcelBytes("MRCXL", dt);
        }

        public async Task<byte[]> ExportExcelDetail(vmMRCXL vmMRCXL)
        {
            var data = await HomepassDetail(vmMRCXL);
            var dt = new DataTable();
            dt.Columns.Add("Homepass ID");
            dt.Columns.Add("Cluster Name");
            dt.Columns.Add("Regional");
            dt.Columns.Add("City");
            dt.Columns.Add("Connected Date");
            dt.Columns.Add("Dismantle Date");

            foreach (var item in data)
            {
                var row = dt.NewRow();
                row["Homepass ID"] = item.HomepassID;
                row["Cluster Name"] = item.ClusterName;
                row["Regional"] = item.RegionName;
                row["City"] = item.City;
                row["Connected Date"] = item.ConnectedDate;
                row["Dismantle Date"] = item.DismantledDate;
                dt.Rows.Add(row);
            }


            return GenerateExcelBytes("MRCXLDetail", dt);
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

        public async Task<vmRecalculateMRCResult?> Recalculate(vmRecalculateMRC vm)
        {
            try
            {
                var parameters = new DynamicParameters();

                parameters.Add("@UserId", _user.UserId);
                parameters.Add("@SONumber", vm.SONumber);
                parameters.Add("@Term", vm.Term);
                parameters.Add("@DGName", vm.DGName);
                parameters.Add("@TotalConnect", vm.TotalConnected);
                parameters.Add("@TotalRevoke", vm.TotalRevoke);

                var baseService = serviceProvider
                    .GetRequiredService<IBaseService<vmRecalculateMRCResult>>();

                var result = baseService
                    .ExecuteStoredProcedureQuery<vmRecalculateMRCResult>(
                        "dbo.uspMRCReCalculate",
                        parameters
                    )
                    .FirstOrDefault();

                return result;
            }
            catch
            {
                throw;
            }
        }
    }
}
