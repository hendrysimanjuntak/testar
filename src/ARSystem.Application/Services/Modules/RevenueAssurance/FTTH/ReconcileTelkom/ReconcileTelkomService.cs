using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.ReconcileTelkom;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FTTH.ReconcileTelkom;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Linq.Expressions;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.FTTH.ReconcileTelkom
{
    public class ReconTelkomService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IReconcileTelkomService
    {
        private readonly CurrentUser _user = applicationContext.User;
        private readonly DateTime _dtNow = DateTime.Now;

        public async Task<IEnumerable<vwFTTHReconGrid>> Summary(vmReconTelkom vmReconTelkom)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var gridService = serviceProvider.GetRequiredService<IvwFTTHReconGridService>();
                Expression<Func<vwFTTHReconGrid, bool>>? filter = null;

                if (!string.IsNullOrWhiteSpace(vmReconTelkom.SubmissionType))
                {
                    filter = gridService.CombineFiltersHelper(filter, x => x.SubmissionType == vmReconTelkom.SubmissionType);
                }

                if (!string.IsNullOrWhiteSpace(vmReconTelkom.Status))
                {
                    filter = gridService.CombineFiltersHelper(filter, x => x.Status == vmReconTelkom.Status);
                }

                if (!string.IsNullOrWhiteSpace(vmReconTelkom.DocumentNumber))
                {
                    filter = gridService.CombineFiltersHelper(filter, x => x.DocumentNumber.Contains(vmReconTelkom.DocumentNumber));
                }

                if (vmReconTelkom.SubmittedDateFrom.HasValue || vmReconTelkom.SubmittedDateTo.HasValue)
                {
                    var start = vmReconTelkom.SubmittedDateFrom?.Date ?? DateTime.MinValue;
                    var end = vmReconTelkom.SubmittedDateTo?.Date ?? DateTime.MaxValue;

                    filter = gridService.CombineFiltersHelper(
                        filter,
                        x => x.SubmittedDate.HasValue &&
                             x.SubmittedDate.Value.Date >= start &&
                             x.SubmittedDate.Value.Date <= end
                    );
                }

                if (vmReconTelkom.InvoiceStartPeriod.HasValue || vmReconTelkom.InvoiceEndPeriod.HasValue)
                {
                    var start = vmReconTelkom.InvoiceStartPeriod?.Date ?? DateTime.MinValue;
                    var end = vmReconTelkom.InvoiceEndPeriod?.Date ?? DateTime.MaxValue;

                    filter = gridService.CombineFiltersHelper(
                        filter,
                        x => x.StartInvoiceDate.HasValue && x.EndInvoiceDate.HasValue &&
                             x.StartInvoiceDate.Value.Date <= end &&
                             x.EndInvoiceDate.Value.Date >= start
                    );
                }

                var result = await gridService.GetListAsync(filter: filter);
                return result;
            }
            catch
            {
                await uow.RollbackAsync();
                throw;
            }
        }

        public async Task<byte[]> ExportExcel(vmReconTelkom vmReconTelkom)
        {
            var data = await Summary(vmReconTelkom);

            var dt = new DataTable();
            dt.Columns.Add("Status");
            dt.Columns.Add("Document Number");
            dt.Columns.Add("Submission Type");
            dt.Columns.Add("Start Invoice Date");
            dt.Columns.Add("End Invoice Date");
            dt.Columns.Add("Start Lease Date");
            dt.Columns.Add("End Lease Date");
            dt.Columns.Add("Total Amount");
            dt.Columns.Add("Submitted Date");
            dt.Columns.Add("Return Category");

            foreach (var item in data)
            {
                var row = dt.NewRow();
                row["Status"] = item.Status ?? "";
                row["Document Number"] = item.DocumentNumber ?? "";
                row["Submission Type"] = item.SubmissionType ?? "";
                row["Start Invoice Date"] = item.StartInvoiceDate?.ToString("dd-MMM-yyyy") ?? "";
                row["End Invoice Date"] = item.EndInvoiceDate?.ToString("dd-MMM-yyyy") ?? "";
                row["Start Lease Date"] = item.StartLeaseDate?.ToString("dd-MMM-yyyy") ?? "";
                row["End Lease Date"] = item.EndLeaseDate?.ToString("dd-MMM-yyyy") ?? "";
                row["Total Amount"] = item.TotalAmount ?? 0;
                row["Submitted Date"] = item.SubmittedDate?.ToString("dd-MMM-yyyy") ?? "";
                row["Return Category"] = item.ReturnCategory?.ToString() ?? "";

                dt.Rows.Add(row);
            }

            return GenerateExcelBytes("Reconcile Telkom", dt);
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

        public async Task<bool> DeleteRecon(vmDeleteRecon vm)
        {
            var uow = unitOfWorkFactory.Create();

            try
            {
                var headerService = serviceProvider.GetRequiredService<ItrxFTTHReconHeaderService>();
                var detailService = serviceProvider.GetRequiredService<ItrxFTTHReconDetailService>();
                var logService = serviceProvider.GetRequiredService<ItrxFTTHReconLogService>();

                var headers = await headerService.GetListAsync(uow, x => x.ID == vm.ID && x.IsActive == true);
                var header = headers.FirstOrDefault();
                if (header == null)
                    throw new Exception("DocumentNumber not found");

                header.IsActive = false;
                header.UpdatedDate = _dtNow;
                header.UpdatedBy = _user.UserId;

                await headerService.UpdateAsync(uow, header);

                var details = await detailService.GetListAsync(uow, x => x.HeaderID == vm.ID && x.IsActive == true);

                if (details.Any())
                {
                    foreach (var row in details)
                    {
                        row.IsActive = false;
                        row.UpdatedDate = _dtNow;
                        header.UpdatedBy = _user.UserId;
                    }
                    await detailService.UpdateBulkAsync(uow, details);
                }

                await logService.AddAsync(uow, new trxFTTHReconLog
                {
                    HeaderID = header.ID,
                    mstRAFTTHStatusID = 1,
                    Remarks = "Delete Data",
                    CreatedBy = _user.UserId,
                    CreatedDate = _dtNow
                });

                await uow.CommitAsync();
                return true;
            }
            catch
            {
                await uow.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<vwFTTHReconLog>> GetLog(vmReconTelkom vm)
        {
            var uow = unitOfWorkFactory.Create();

            try
            {
                var service = serviceProvider.GetRequiredService<IvwFTTHReconLogService>();

                Expression<Func<vwFTTHReconLog, bool>>? filter = null;

                if (vm.ID > 0)
                {
                    filter = service.CombineFiltersHelper(filter, f => f.HeaderID == vm.ID);
                }

                return (await service.GetListAsync(filter: filter)).OrderByDescending(x => x.ActivityDate).ToList();
            }
            catch
            {
                await uow.RollbackAsync();
                throw;
            }
        }
    }
}