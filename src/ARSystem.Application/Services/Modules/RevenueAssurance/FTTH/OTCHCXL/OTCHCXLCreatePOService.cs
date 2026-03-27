using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.OTXHCXL;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FTTH.OTCHCXL;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using Path = System.IO.Path;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.FTTH.OTCHCXL
{
    public class OTCHCXLCreatePOService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IOTCHCXLCreatePOService
    {
        private readonly CurrentUser _user = applicationContext.User;
        private readonly DateTime _dtNow = DateTime.Now;

        public async Task<IEnumerable<vmFTTHOTCHXCLPreview>> ValidatePO(vmFTTHOTCHXCL vmFTTHOTCHXCL)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                if (vmFTTHOTCHXCL.HomepassID == null || !vmFTTHOTCHXCL.HomepassID.Any())
                    throw new ArgumentException("HomepassID is required");

                var eligibleSvc = serviceProvider.GetRequiredService<IvwRAFTTHRTIOTCEligiblesService>();
                var trxDetailSvc = serviceProvider.GetRequiredService<ItrxRAFTTHOTCHCXLDetailService>();
                var headerSvc = serviceProvider.GetRequiredService<ItrxRAFTTHOTCHCXLService>();

                var eligibles = await eligibleSvc.GetListAsync(x =>
                    vmFTTHOTCHXCL.HomepassID.Contains(x.HomepassID) &&
                    (
                        x.ConnectedDate.HasValue &&
                         x.ConnectedDate.Value >= vmFTTHOTCHXCL.StartInvoiceDate &&
                         x.ConnectedDate.Value <= vmFTTHOTCHXCL.EndInvoiceDate
                        ||
                        x.DismantledDate.HasValue &&
                         x.DismantledDate.Value >= vmFTTHOTCHXCL.StartInvoiceDate &&
                         x.DismantledDate.Value <= vmFTTHOTCHXCL.EndInvoiceDate
                    )
                );

                var eligibleHomepassIDs = eligibles.Select(x => x.HomepassID).ToList();
                var eligibleSONumbers = eligibles.Select(x => x.SONumber).ToList();

                var existingDetails = await trxDetailSvc.GetListAsync(t =>
                    eligibleHomepassIDs.Contains(t.HomepassID) &&
                    eligibleSONumbers.Contains(t.SONumber)
                );

                var headerIDs = existingDetails.Select(x => x.HeaderID).Distinct().ToList();
                var headers = await headerSvc.GetListAsync(x => headerIDs.Contains(x.ID));

                var eligibleDict = eligibles.ToDictionary(x => x.HomepassID);
                var detailDict = existingDetails
                    .GroupBy(x => new { x.HomepassID, x.SONumber })
                    .ToDictionary(g => g.Key, g => g.FirstOrDefault());
                var headerDict = headers.ToDictionary(x => x.ID);

                var result = new List<vmFTTHOTCHXCLPreview>();
                foreach (var hp in vmFTTHOTCHXCL.HomepassID)
                {
                    if (!eligibleDict.TryGetValue(hp, out var data))
                    {
                        result.Add(new vmFTTHOTCHXCLPreview
                        {
                            HomepassID = hp,
                            RemarkMessage = "No eligible data found for this Homepass ID"
                        });
                        continue;
                    }

                    var preview = new vmFTTHOTCHXCLPreview
                    {
                        ID = data.ID,
                        HomepassID = data.HomepassID,
                        WOID = data.WOID,
                        SONumber = data.SONumber,
                        ConnectivityStatus = data.ConnectivityStatus,
                        ResidenceName = data.ResidenceName,
                        ProvinceName = data.ProvinceName,
                        RegionName = data.RegionName,
                        ConnectedDate = data.ConnectedDate,
                        DismantledDate = data.DismantledDate,
                        ConnectedPrice = data.ConnectedPrice,
                        DismantledPrice = data.DismantledPrice
                    };

                    var detailKey = new { data.HomepassID, data.SONumber };
                    if (detailDict.TryGetValue(detailKey, out var exist) && exist != null)
                    {
                        if (headerDict.TryGetValue(exist.HeaderID, out var header))
                        {
                            preview.RemarkMessage =
                                $"The WO ID has already been processed under PO Number: {header.PONumber}";
                        }
                    }
                    result.Add(preview);
                }
                return result;
            }
            catch
            {
                await uow.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> SubmitPO(vmFTTHOTCHCXLSubmit vmFTTHOTCHCXLSubmit)
        {
            var uow = unitOfWorkFactory.Create();

            try
            {
                if (vmFTTHOTCHCXLSubmit == null)
                    throw new Exception("Request is null");

                if (vmFTTHOTCHCXLSubmit.Header == null)
                    throw new Exception("Header is required");

                if (vmFTTHOTCHCXLSubmit.Details == null || !vmFTTHOTCHCXLSubmit.Details.Any())
                    throw new Exception("Detail is empty");

                var headerSvc = serviceProvider.GetRequiredService<ItrxRAFTTHOTCHCXLService>();
                var detailSvc = serviceProvider.GetRequiredService<ItrxRAFTTHOTCHCXLDetailService>();
                var documentService = serviceProvider.GetRequiredService<ItrxARDocumentService>();

                //File Document PO
                var filePO = vmFTTHOTCHCXLSubmit.Header.FileDocumentPO;
                string folderPathPO = HostingHelper.GetFolderPathByEnvironment("RA", "FTTH");
                string fullFilePathPO = FileHelper.GenerateFilePath(folderPathPO, filePO.FileName);

                await FileHelper.SaveFileAsync(filePO, fullFilePathPO);

                string searchStringPO = Path.DirectorySeparatorChar + "RA" + Path.DirectorySeparatorChar;
                int areaIndexPO = fullFilePathPO.IndexOf(searchStringPO, StringComparison.OrdinalIgnoreCase);
                string relativePathPO = fullFilePathPO.Substring(areaIndexPO).Replace("\\", "/");

                if (!relativePathPO.StartsWith("/"))
                {
                    relativePathPO = "/" + relativePathPO;
                }

                //File Document Homepass
                var fileHP = vmFTTHOTCHCXLSubmit.Header.FileDocumentHP;
                string folderPathHP = HostingHelper.GetFolderPathByEnvironment("RA", "FTTH");
                string fullFilePathHP = FileHelper.GenerateFilePath(folderPathHP, fileHP.FileName);

                await FileHelper.SaveFileAsync(fileHP, fullFilePathHP);

                string searchStringHP = Path.DirectorySeparatorChar + "RA" + Path.DirectorySeparatorChar;
                int areaIndexHP = fullFilePathHP.IndexOf(searchStringHP, StringComparison.OrdinalIgnoreCase);
                string relativePathHP = fullFilePathHP.Substring(areaIndexHP).Replace("\\", "/");

                if (!relativePathHP.StartsWith("/"))
                {
                    relativePathHP = "/" + relativePathHP;
                }

                var header = new trxRAFTTHOTCHCXL
                {
                    PONumber = vmFTTHOTCHCXLSubmit.Header.PONumber,
                    mstRAFTTHStatusID = 0,
                    PODate = vmFTTHOTCHCXLSubmit.Header.PODate,
                    CustomerID = vmFTTHOTCHCXLSubmit.Header.CustomerID,
                    CompanyID = vmFTTHOTCHCXLSubmit.Header.CompanyID,
                    StartInvoiceDate = vmFTTHOTCHCXLSubmit.Header.StartInvoiceDate,
                    EndInvoiceDate = vmFTTHOTCHCXLSubmit.Header.EndInvoiceDate,
                    TotalHomepass = vmFTTHOTCHCXLSubmit.Header.TotalHomepass,
                    TotalConnected = vmFTTHOTCHCXLSubmit.Header.TotalConnected,
                    TotalDismantled = vmFTTHOTCHCXLSubmit.Header.TotalDismantled,
                    TotalConnectedPrice = vmFTTHOTCHCXLSubmit.Header.TotalConnectedPrice,
                    TotalDismantledPrice = vmFTTHOTCHCXLSubmit.Header.TotalDismantledPrice,
                    TotalAmountCurrent = vmFTTHOTCHCXLSubmit.Header.TotalAmountCurrent,
                    UploadRemark = vmFTTHOTCHCXLSubmit.Header.UploadRemark,
                    POFileName = Path.GetFileName(fullFilePathPO),
                    POFilePath = relativePathPO,
                    HPFileName = Path.GetFileName(fullFilePathHP),
                    HPFilePath = relativePathHP,
                    CreatedDate = _dtNow,
                    CreatedBy = _user.UserId
                };

                await headerSvc.AddAsync(uow, header);
                await uow.SaveChangesAsync();

                var documents = new List<trxARDocument>();

                documents.Add(new trxARDocument()
                {
                    trxID = header.ID.ToString(),
                    Modul = "RTI OTC XL",
                    OriginalFileName = filePO.FileName,
                    FileName = Path.GetFileName(fullFilePathPO),
                    FilePath = relativePathPO
                });

                documents.Add(new trxARDocument()
                {
                    trxID = header.ID.ToString(),
                    Modul = "RTI OTC XL",
                    OriginalFileName = fileHP.FileName,
                    FileName = Path.GetFileName(fullFilePathHP),
                    FilePath = relativePathHP
                });

                await documentService.AddBulkAsync(uow, documents);

                long headerId = header.ID;

                var detailEntities = vmFTTHOTCHCXLSubmit.Details.Select(d => new trxRAFTTHOTCHCXLDetail
                {
                    HeaderID = headerId,
                    SONumber = d.SONumber,
                    WOID = d.WOID,
                    Term = d.Term,
                    HomepassID = d.HomepassID,
                    ConnectivityStatus = d.ConnectivityStatus,
                    RegionName = d.RegionName,
                    ProvinceName = d.ProvinceName,
                    ResidenceName = d.ResidenceName,
                    ConnectedDate = d.ConnectedDate,
                    DismantledDate = d.DismantledDate,
                    ConnectedPrice = d.ConnectedPrice,
                    DismantledPrice = d.DismantledPrice,
                    CreatedDate = _dtNow,
                    CreatedBy = _user.UserId
                }).ToList();

                await detailSvc.AddBulkAsync(uow, detailEntities);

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
            var data = await ValidatePO(vmFTTHOTCHXCL);

            var dt = new DataTable();
            dt.Columns.Add("Homepass ID");
            dt.Columns.Add("WO ID");
            dt.Columns.Add("SONumber");
            dt.Columns.Add("Status Homepass");
            dt.Columns.Add("Residence");
            dt.Columns.Add("Province");
            dt.Columns.Add("Regional");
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
                row["Homepass Status"] = item.ConnectivityStatus ?? "";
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

        public async Task<byte[]> DownloadTemplate()
        {
            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Template");

                ws.Cell(1, 1).Value = "Homepass ID";
                ws.Cell(1, 1).Style.Font.Bold = true;
                ws.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                var inputRange = ws.Range("A1:A101");

                inputRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                inputRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                ws.Range("A1:A1").SetAutoFilter();

                ws.Column(1).Width = 35;

                ws.SheetView.FreezeRows(1);

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }


        public async Task<IEnumerable<vmFTTHOTCHXCLPreview>> ParseHomepassExcel(IFormFile file)
        {
            var result = new List<vmFTTHOTCHXCLPreview>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            ms.Position = 0;

            using var workbook = new XLWorkbook(ms);
            var ws = workbook.Worksheets.First();

            var header = ws.Cell(1, 1).GetString().Trim();
            if (header.Replace(" ", "").Trim().ToLower() != "homepassid")
                return Enumerable.Empty<vmFTTHOTCHXCLPreview>();

            var lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;

            for (int row = 2; row <= lastRow; row++)
            {
                var value = ws.Cell(row, 1).GetString().Trim();
                if (string.IsNullOrWhiteSpace(value))
                    continue;

                if (seen.Contains(value))
                {
                    result.Add(new vmFTTHOTCHXCLPreview
                    {
                        HomepassID = value,
                        RemarkMessage = $"Duplicate Homepass ID at row {row}"
                    });
                    continue;
                }

                seen.Add(value);

                result.Add(new vmFTTHOTCHXCLPreview
                {
                    HomepassID = value,
                });
            }

            if (!result.Any())
                throw new Exception("No valid Homepass ID found");

            return result;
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
