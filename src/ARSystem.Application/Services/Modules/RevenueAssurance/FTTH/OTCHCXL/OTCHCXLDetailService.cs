using ARSystem.Application.Helpers;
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
    public class OTCHCXLDetailService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IOTCHCXLDetailService
    {
        private readonly CurrentUser _user = applicationContext.User;
        private readonly DateTime _dtNow = DateTime.Now;
        public async Task<IEnumerable<vwRAFTTHOTCDetail>> DetailSummary(vmFTTHOTCHXCL vmFTTHOTCHXCL)
        {
            var uow = unitOfWorkFactory.Create();

            try
            {
                var detailService = serviceProvider.GetRequiredService<IvwRAFTTHOTCDetailService>();

                Expression<Func<vwRAFTTHOTCDetail, bool>> filter = f => true;

                if (!string.IsNullOrWhiteSpace(vmFTTHOTCHXCL.PONumber))
                {
                    filter = detailService.CombineFiltersHelper(filter, x => x.PONumber == vmFTTHOTCHXCL.PONumber);
                }

                var result = await detailService.GetListAsync(uow, filter);

                return result;
            }
            catch
            {
                await uow.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> SaveDetail(vmFTTHOTCHCXLSaveDetail vmFTTHOTCHCXLSaveDetail)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                if (vmFTTHOTCHCXLSaveDetail.HeaderID <= 0)
                    throw new Exception("HeaderID is required");

                var detailSvc = serviceProvider.GetRequiredService<ItrxRAFTTHOTCHCXLDetailService>();
                var headerSvc = serviceProvider.GetRequiredService<ItrxRAFTTHOTCHCXLService>();
                var documentSvc = serviceProvider.GetRequiredService<ItrxARDocumentService>();

                var header = await headerSvc.GetByPKAsync(uow, vmFTTHOTCHCXLSaveDetail.HeaderID);

                if (vmFTTHOTCHCXLSaveDetail.FileDocumentPO != null)
                {
                    var filePO = vmFTTHOTCHCXLSaveDetail.FileDocumentPO;
                    string folderPathPO = HostingHelper.GetFolderPathByEnvironment("RA", "FTTH");
                    string fullFilePathPO = FileHelper.GenerateFilePath(folderPathPO, filePO.FileName);
                    await FileHelper.SaveFileAsync(filePO, fullFilePathPO);
                    string searchStringPO = Path.DirectorySeparatorChar + "RA" + Path.DirectorySeparatorChar;
                    int areaIndexPO = fullFilePathPO.IndexOf(searchStringPO, StringComparison.OrdinalIgnoreCase);
                    string relativePathPO = fullFilePathPO.Substring(areaIndexPO).Replace("\\", "/");
                    if (!relativePathPO.StartsWith("/"))
                        relativePathPO = "/" + relativePathPO;

                    var documentData = await documentSvc.GetListAsync(uow, x =>
                        x.trxID == vmFTTHOTCHCXLSaveDetail.HeaderID.ToString() &&
                        x.Modul == "RTI OTC XL" &&
                        x.IsActive == true);
                    var document = documentData.FirstOrDefault();
                    if (document != null)
                    {
                        document.OriginalFileName = filePO.FileName;
                        document.FileName = Path.GetFileName(fullFilePathPO);
                        document.FilePath = relativePathPO;
                        document.UpdatedBy = _user.UserId;
                        document.UpdatedDate = _dtNow;
                        await documentSvc.UpdateAsync(uow, document);
                    }

                    if (header == null)
                        throw new Exception("Header data not found");
                    header.POFileName = Path.GetFileName(fullFilePathPO);
                    header.POFilePath = relativePathPO;
                }

                bool hasPriceUpdate = (vmFTTHOTCHCXLSaveDetail.ConnectedPrice > 0 || vmFTTHOTCHCXLSaveDetail.DismantledPrice > 0);

                if (hasPriceUpdate)
                {
                    var details = await detailSvc.GetListAsync(uow, x => x.HeaderID == vmFTTHOTCHCXLSaveDetail.HeaderID);
                    if (!details.Any())
                        throw new Exception("Detail data not found");
                    foreach(var item in details)
                    {
                        item.ConnectedPrice = vmFTTHOTCHCXLSaveDetail.ConnectedPrice;
                        item.DismantledPrice = vmFTTHOTCHCXLSaveDetail.DismantledPrice;
                    }

                    await detailSvc.UpdateBulkAsync(uow, details);

                    header.TotalConnectedPrice = details.Sum(x => x.ConnectedPrice);
                    header.TotalDismantledPrice = details.Sum(x => x.DismantledPrice);
                    header.TotalAmountCurrent = header.TotalConnectedPrice + header.TotalDismantledPrice;
                }
                await headerSvc.UpdateAsync(uow, header);

                await uow.SaveChangesAsync();
                await uow.CommitAsync();
                return true;
            }
            catch
            {
                await uow.RollbackAsync();
                throw;
            }
        }

        public async Task<byte[]> ExportExcel(vmFTTHOTCHXCL vmFTTHOTCHXCL)
        {
            var data = await DetailSummary(vmFTTHOTCHXCL);

            var dt = new DataTable();
            dt.Columns.Add("Homepass ID");
            dt.Columns.Add("WO ID");
            dt.Columns.Add("SONumber");
            dt.Columns.Add("Homepass Status");
            dt.Columns.Add("Residence");
            dt.Columns.Add("Province");
            dt.Columns.Add("Residence");
            dt.Columns.Add("Connected Date");
            dt.Columns.Add("Dismantle Date");
            dt.Columns.Add("Connected Price");
            dt.Columns.Add("Dismantle Price");

            foreach (var item in data)
            {
                var row = dt.NewRow();
                row["Homepass ID"] = item.HomepassID ?? "";
                row["WO ID"] = item.WOID ?? "";
                row["SONumber"] = item.SONumber ?? "";
                row["Homepass Status"] = item.StatusName ?? "";
                row["Residence"] = item.ResidenceName ?? "";
                row["Province"] = item.ProvinceName ?? "";
                row["Residence"] = item.ResidenceName ?? "";
                row["Connected Date"] = item.ConnectedDate?.ToString("dd-MMM-yyyy") ?? "";
                row["Dismantle Date"] = item.DismantledDate?.ToString("dd-MMM-yyyy") ?? "";
                row["Connected Price"] = item.ConnectedPrice ?? 0;
                row["Dismantle Price"] = item.DismantledPrice ?? 0;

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