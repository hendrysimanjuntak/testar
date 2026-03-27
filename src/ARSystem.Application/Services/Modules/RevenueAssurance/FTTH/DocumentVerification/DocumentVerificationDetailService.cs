using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.DocumentVerification;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FTTH.DocumentVerification;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Linq.Expressions;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.FTTH.DocumentVerification
{
    public class DocumentVerificationDetailService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IDocumentVerificationDetailService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public async Task<bool> ApproveReject(vmFTTHDocumentVerificationStatus vmFTTHDocumentVerificationStatus)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                if (vmFTTHDocumentVerificationStatus == null || vmFTTHDocumentVerificationStatus.SoNumbers == null || !vmFTTHDocumentVerificationStatus.SoNumbers.Any())
                    throw new Exception("Invalid request data");

                var headerService = serviceProvider
                    .GetRequiredService<ItrxRAFTTHHomepassVerificationHeaderService>();

                string approvalStatus = vmFTTHDocumentVerificationStatus.Action?.ToLower() == "approve"
                    ? "Approved"
                    : "Rejected";

                Expression<Func<trxRAFTTHHomepassVerificationHeader, bool>> filter =
                    f => vmFTTHDocumentVerificationStatus.SoNumbers.Contains(f.SONumber);

                var headers = await headerService.GetListAsync(uow, filter: filter);

                if (!headers.Any())
                    throw new Exception("Verification header not found");

                foreach (var header in headers)
                {
                    header.ApprovalStatus = approvalStatus;
                    header.UpdatedDate = DateTime.Now;
                    header.UpdatedBy = _user.UserId;
                }

                await headerService.UpdateBulkAsync(uow, headers);
                await uow.CommitAsync();

                return true;
            }
            catch
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw;
            }
        }

        public async Task<bool> SubmitDetail(vmSubmitDocumentVerificationRequest vmSubmitDocumentVerificationRequest)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                if (vmSubmitDocumentVerificationRequest == null || string.IsNullOrWhiteSpace(vmSubmitDocumentVerificationRequest.SoNumber))
                    throw new Exception("Invalid request data");

                if (vmSubmitDocumentVerificationRequest.Items == null || !vmSubmitDocumentVerificationRequest.Items.Any())
                    throw new Exception("Detail items is empty");

                if (vmSubmitDocumentVerificationRequest.Items.Any(x => x.Status == "NOK" && string.IsNullOrWhiteSpace(x.Remarks)))
                    throw new Exception("Remarks is required for NOK document");

                var headerService = serviceProvider.GetRequiredService<ItrxRAFTTHHomepassVerificationHeaderService>();
                var detailService = serviceProvider.GetRequiredService<ItrxRAFTTHHomepassVerificationDetailService>();
                Expression<Func<trxRAFTTHHomepassVerificationHeader, bool>> headerFilter = f => f.SONumber == vmSubmitDocumentVerificationRequest.SoNumber && f.CustomerWOID == vmSubmitDocumentVerificationRequest.CustomerWoId;
                var header = (await headerService.GetListAsync(uow, filter: headerFilter)).FirstOrDefault();

                if (header == null)
                    throw new Exception("Verification header not found");

                Expression<Func<trxRAFTTHHomepassVerificationDetail, bool>> detailFilter = f => f.SONumber == vmSubmitDocumentVerificationRequest.SoNumber;

                var details = await detailService.GetListAsync(uow, filter: detailFilter);

                if (!details.Any())
                    throw new Exception("Verification detail not found");

                foreach (var item in vmSubmitDocumentVerificationRequest.Items)
                {
                    var detail = details.FirstOrDefault(d => d.Document == item.Document);
                    if (detail == null) continue;

                    detail.Status = item.Status;
                    detail.Remarks = item.Remarks;
                    detail.UpdatedDate = DateTime.Now;
                    detail.UpdatedBy = _user.UserId;
                }

                await detailService.UpdateBulkAsync(uow, details);
                var hasNok = vmSubmitDocumentVerificationRequest.Items.Any(x => x.Status == "NOK");

                header.ApprovalStatus = hasNok ? "Rejected" : "Approved";
                header.UpdatedDate = DateTime.Now;
                header.UpdatedBy = _user.UserId;

                await headerService.UpdateAsync(uow, header);
                await uow.CommitAsync();

                return true;
            }
            catch(Exception ex)
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw;
            }
        }


        public async Task<IEnumerable<vwDocumentVerificationApprovalLog>> LogApproval(vmFTTHDashboardSummaryDocumentVerification vm)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var service = serviceProvider.GetRequiredService<IvwDocumentVerificationApprovalLogService>();

                Expression<Func<vwDocumentVerificationApprovalLog, bool>>? filter = null;

                if (!string.IsNullOrWhiteSpace(vm.SoNumber))
                {
                    var soList = vm.SoNumber.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();

                    filter = service.CombineFiltersHelper(filter,f => soList.Contains(f.SONumber!));
                }

                return await service.GetListAsync(filter: filter);
            }
            catch
            {
                await uow.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<vwPRJFTTHWOUploadFile>> LogDocument(vmFTTHDashboardSummaryDocumentVerification vm)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var service = serviceProvider.GetRequiredService<IvwPRJFTTHWOUploadFileService>();

                Expression<Func<vwPRJFTTHWOUploadFile, bool>>? filter = null;

                if (!string.IsNullOrWhiteSpace(vm.CustomerWoId))
                {
                    var soList = vm.CustomerWoId.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();

                    filter = service.CombineFiltersHelper(filter, f => soList.Contains(f.UniqueID!));
                }

                return await service.GetListAsync(filter: filter);
            }
            catch
            {
                await uow.RollbackAsync();
                throw;
            }
        }

        public async Task<byte[]> ExportLogExcel(vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification)
        {
            var data = await LogApproval(vmFTTHDashboardSummaryDocumentVerification);

            var dt = new DataTable();
            dt.Columns.Add("Document Name");
            dt.Columns.Add("Status");
            dt.Columns.Add("Created Date");
            dt.Columns.Add("Created By");
            dt.Columns.Add("Updated Date");
            dt.Columns.Add("Updated By");

            foreach (var item in data)
            {
                var row = dt.NewRow();
                row["Document Name"] = item.Document;
                row["Status"] = item.Status ?? "";
                row["Created Date"] = item.CreatedDate;
                row["Created By"] = item.CreatedBy ?? "";
                row["Updated Date"] = item.UpdatedDate;
                row["Updated By"] = item.UpdateBy ?? "";
                dt.Rows.Add(row);
            }


            return GenerateExcelBytes("Detail Approval Verification", dt);
        }

        public async Task<byte[]> ExportDocumentExcel(vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification)
        {
            var data = await LogDocument(vmFTTHDashboardSummaryDocumentVerification);

            var dt = new DataTable();
            dt.Columns.Add("Document Name");
            dt.Columns.Add("Integration Status");
            dt.Columns.Add("Created Date");
            dt.Columns.Add("Created By");

            foreach (var item in data)
            {
                var row = dt.NewRow();
                row["Document Name"] = item.FileName;
                row["Integration Status"] = item.APIStatus ?? "";
                row["Created Date"] = item.CreatedDate;
                row["Created By"] = item.CreatedBy ?? "";
                dt.Rows.Add(row);
            }


            return GenerateExcelBytes("Detail Log Verification", dt);
        }

        public async Task<byte[]> ExportDetailExcel(vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification)
        {
            var data = await LogApproval(vmFTTHDashboardSummaryDocumentVerification);

            var dt = new DataTable();
            dt.Columns.Add("Document");
            dt.Columns.Add("Action");
            dt.Columns.Add("Remarks");

            foreach (var item in data)
            {
                var row = dt.NewRow();
                row["Document"] = item.Document ?? "";
                row["Action"] = item.Status ?? "";
                row["Remarks"] = item.Remarks ?? "";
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
    }
}
