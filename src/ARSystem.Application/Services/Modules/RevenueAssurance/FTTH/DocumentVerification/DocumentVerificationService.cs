using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.DocumentVerification;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FTTH.DocumentVerification;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Linq.Expressions;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.FTTH.DocumentVerification
{
    public class DocumentVerificationService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IDocumentVerificationService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public async Task<IEnumerable<stgHPVerification>> Summary(vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var stgHPVerificationService = serviceProvider.GetRequiredService<IstgHPVerificationService>();
                Expression<Func<stgHPVerification, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(vmFTTHDashboardSummaryDocumentVerification.Customer))
                {
                    customFilter = stgHPVerificationService.CombineFiltersHelper(customFilter, f => f.Customer == vmFTTHDashboardSummaryDocumentVerification.Customer);
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHDashboardSummaryDocumentVerification.SoNumber))
                {
                    var soList = vmFTTHDashboardSummaryDocumentVerification.SoNumber
                        .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Trim())
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .Take(200)
                        .ToList();

                    if (soList.Any())
                    {
                        customFilter = stgHPVerificationService.CombineFiltersHelper(
                            customFilter,
                            f => soList.Contains(f.SONumber)
                        );
                    }
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHDashboardSummaryDocumentVerification.TbigWoId))
                {
                    customFilter = stgHPVerificationService.CombineFiltersHelper(customFilter, f => f.WOID == vmFTTHDashboardSummaryDocumentVerification.TbigWoId);
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHDashboardSummaryDocumentVerification.CustomerWoId))
                {
                    customFilter = stgHPVerificationService.CombineFiltersHelper(customFilter, f => f.CustomerWOID == vmFTTHDashboardSummaryDocumentVerification.CustomerWoId);
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHDashboardSummaryDocumentVerification.HomepassId))
                {
                    customFilter = stgHPVerificationService.CombineFiltersHelper(customFilter, f => f.HomepassID == vmFTTHDashboardSummaryDocumentVerification.HomepassId);
                }
                if (!string.IsNullOrWhiteSpace(vmFTTHDashboardSummaryDocumentVerification.ApprovalStatus))
                {
                    customFilter = stgHPVerificationService.CombineFiltersHelper(customFilter, f => f.ApprovalStatus == vmFTTHDashboardSummaryDocumentVerification.ApprovalStatus);
                }
                if (vmFTTHDashboardSummaryDocumentVerification.InstallationDate.HasValue)
                {
                    var installDate = vmFTTHDashboardSummaryDocumentVerification.InstallationDate.Value.Date;
                    customFilter = stgHPVerificationService.CombineFiltersHelper(
                        customFilter,
                        f => f.InstallationDate.HasValue && f.InstallationDate.Value.Date == installDate
                    );
                }
                if (vmFTTHDashboardSummaryDocumentVerification.DeploymentBatch.HasValue)
                {
                    var batch = vmFTTHDashboardSummaryDocumentVerification.DeploymentBatch.Value;

                    customFilter = stgHPVerificationService.CombineFiltersHelper(
                        customFilter,
                        f => f.DeploymentBatch == batch
                    );
                }
                if (vmFTTHDashboardSummaryDocumentVerification.StartLeaseDate.HasValue)
                {
                    var startDate = vmFTTHDashboardSummaryDocumentVerification.StartLeaseDate.Value.Date;

                    customFilter = stgHPVerificationService.CombineFiltersHelper(
                        customFilter,
                        f => f.StartLeaseDate.HasValue
                             && f.StartLeaseDate.Value.Date >= startDate
                    );
                }

                if (vmFTTHDashboardSummaryDocumentVerification.EndLeaseDate.HasValue)
                {
                    var endDate = vmFTTHDashboardSummaryDocumentVerification.EndLeaseDate.Value.Date;

                    customFilter = stgHPVerificationService.CombineFiltersHelper(
                        customFilter,
                        f => f.EndLeaseDate.HasValue
                             && f.EndLeaseDate.Value.Date <= endDate
                    );
                }



                var result = await stgHPVerificationService.GetListAsync(filter: customFilter);
                return result;
            }
            catch (Exception)
            {
                await uow.RollbackAsync();
                throw;
            }
        }


        public async Task<bool> ApproveReject(vmFTTHDocumentVerificationStatus vmFTTHDocumentVerificationStatus)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                if (vmFTTHDocumentVerificationStatus == null || vmFTTHDocumentVerificationStatus.SoNumbers == null || !vmFTTHDocumentVerificationStatus.SoNumbers.Any())
                    throw new Exception("Invalid request data");

                var headerService = serviceProvider.GetRequiredService<ItrxRAFTTHHomepassVerificationHeaderService>();
                var stgService = serviceProvider.GetRequiredService<IstgHPVerificationService>();

                string approvalStatus = vmFTTHDocumentVerificationStatus.Action?.ToLower() == "approve"
                    ? "Approved"
                    : "Rejected";

                Expression<Func<trxRAFTTHHomepassVerificationHeader, bool>> filter =
                    f => vmFTTHDocumentVerificationStatus.SoNumbers.Contains(f.SONumber);

                var headers = await headerService.GetListAsync(uow, filter: filter);
                var stgHP = await stgService.GetListAsync(uow, f => vmFTTHDocumentVerificationStatus.SoNumbers.Contains(f.SONumber));

                if (!headers.Any() || !stgHP.Any())
                    throw new Exception("Homepass Verification not found");


                foreach (var header in headers)
                {
                    header.ApprovalStatus = approvalStatus;
                    header.UpdatedDate = DateTime.Now;
                    header.UpdatedBy = _user.UserId;
                }

                await headerService.UpdateBulkAsync(uow, headers);

                foreach (var stg in stgHP)
                {
                    stg.ApprovalStatus = approvalStatus;
                }

                await stgService.UpdateBulkAsync(uow, stgHP);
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
            catch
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

                    filter = service.CombineFiltersHelper(filter, f => soList.Contains(f.SONumber!));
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



        public async Task<byte[]> ExportSummaryExcel(vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification)
        {
            var data = await Summary(vmFTTHDashboardSummaryDocumentVerification);

            var dt = new DataTable();
            dt.Columns.Add("Customer");
            dt.Columns.Add("So Number");
            dt.Columns.Add("Homepass ID");
            dt.Columns.Add("Approval Status");
            dt.Columns.Add("Deployment Batch");
            dt.Columns.Add("Customer WO ID");
            dt.Columns.Add("TBIG WO ID");
            dt.Columns.Add("Installation Status");
            dt.Columns.Add("Installation Date");
            dt.Columns.Add("Start Lease Date");
            dt.Columns.Add("End Lease Date");

            foreach (var item in data)
            {
                var row = dt.NewRow();
                row["Customer"] = "XL";
                row["So Number"] = item.SONumber ?? "-";
                row["Homepass ID"] = item.HomepassID ?? "-";
                row["Approval Status"] = item.ApprovalStatus ?? "-";
                row["Deployment Batch"] = item.DeploymentBatch.ToString();
                row["Customer WO ID"] = item.CustomerWOID ?? "-";
                row["TBIG WO ID"] = item.WOID ?? "-";
                row["Installation Status"] = item.InstallationStatus ?? "-";
                row["Installation Date"] = item.InstallationDate == null ? "-" : item.InstallationDate.Value.ToString("yyyy-MM-dd");
                row["Start Lease Date"] = item.StartLeaseDate.Value.ToString("yyyy-MM-dd");
                row["End Lease Date"] = item.EndLeaseDate.Value.ToString("yyyy-MM-dd");
                dt.Rows.Add(row);
            }


            return GenerateExcelBytes("Summary Document Verification", dt);
        }

        public async Task<byte[]> ExportDetailExcel(vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification)
        {
            var data = await Summary(vmFTTHDashboardSummaryDocumentVerification);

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
                row["Customer"] = "XL";
                row["So Number"] = item.SONumber ?? "-";
                row["Homepass ID"] = item.HomepassID ?? "-";
                row["Approval Status"] = item.ApprovalStatus ?? "-";
                dt.Rows.Add(row);
            }


            return GenerateExcelBytes("Detail Document Verification", dt);
        }

        public async Task<byte[]> ExportLogExcel(vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification)
        {
            var data = await Summary(vmFTTHDashboardSummaryDocumentVerification);

            var dt = new DataTable();
            dt.Columns.Add("Document Name");
            dt.Columns.Add("Integration Status");
            dt.Columns.Add("Created Date");
            dt.Columns.Add("Created By");

            foreach (var item in data)
            {
                var row = dt.NewRow();
                row["Customer"] = "XL";
                row["So Number"] = item.SONumber ?? "-";
                row["Homepass ID"] = item.HomepassID ?? "-";
                row["Approval Status"] = item.ApprovalStatus ?? "-";
                dt.Rows.Add(row);
            }


            return GenerateExcelBytes("Detail Log Verification", dt);
        }

        public async Task<byte[]> ExportDocumentExcel(vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification)
        {
            var data = await Summary(vmFTTHDashboardSummaryDocumentVerification);

            var dt = new DataTable();
            dt.Columns.Add("Photo");
            dt.Columns.Add("Document");
            dt.Columns.Add("Action");
            dt.Columns.Add("Remarks");

            foreach (var item in data)
            {
                var row = dt.NewRow();
                row["Customer"] = "XL";
                row["So Number"] = item.SONumber ?? "-";
                row["Homepass ID"] = item.HomepassID ?? "-";
                row["Approval Status"] = item.ApprovalStatus ?? "-";
                dt.Rows.Add(row);
            }


            return GenerateExcelBytes("Detail Log Document Verification", dt);
        }

        public async Task<byte[]> DownloadTemplate()
        {
            var dt = new DataTable();
            dt.Columns.Add("SoNumber");

            return GenerateExcelBytes("Download Template", dt);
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


        public async Task<IEnumerable<vmReadExcel>> ParseSoNumberExcel(IFormFile file)
        {
            var result = new List<vmReadExcel>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            ms.Position = 0;

            using var workbook = new XLWorkbook(ms);
            var ws = workbook.Worksheets.First();

            var header = ws.Cell(1, 1).GetString().Trim();
            if (header.ToLower() != "sonumber")
                throw new Exception("Invalid template. Header must be 'SoNumber'");

            var lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;

            if (lastRow > 1001)
                throw new Exception("Maximum 1000 SoNumber allowed");

            for (int row = 2; row <= lastRow; row++)
            {
                var value = ws.Cell(row, 1).GetString().Trim();
                if (string.IsNullOrWhiteSpace(value))
                    continue;

                if (seen.Contains(value))
                {
                    result.Add(new vmReadExcel
                    {
                        SoNumber = value,
                        RemarkMessage = $"Duplicate SoNumber at row {row}"
                    });
                    continue;
                }

                seen.Add(value);

                result.Add(new vmReadExcel
                {
                    SoNumber = value
                });
            }

            if (!result.Any())
                throw new Exception("No valid SoNumber found");

            return result;
        }




    }
}
