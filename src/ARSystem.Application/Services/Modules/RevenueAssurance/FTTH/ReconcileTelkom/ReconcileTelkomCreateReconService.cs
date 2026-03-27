using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.ReconcileTelkom;
using ARSystem.Domain.Enums.RevenueAssurance.FTTH;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FTTH.ReconcileTelkom;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Globalization;
using ARSystem.Application.Helpers;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.FTTH.ReconcileTelkom
{
    public class ReconcileTelkomCreateReconService : IReconcileTelkomCreateReconService
    {
        private readonly IUnitOfWorkFactory _uowFactory;
        private readonly IServiceProvider _sp;
        private readonly CurrentUser _user;
        private readonly DateTime _dtNow;

        public ReconcileTelkomCreateReconService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceProvider serviceProvider,
            IApplicationContext applicationContext)
        {
            _uowFactory = unitOfWorkFactory;
            _sp = serviceProvider;
            _user = applicationContext.User;
            _dtNow = DateTime.Now;
        }

        public async Task<List<vmFTTHReconTelkomPreview>> PreviewRecon(List<vmFTTHReconTelkomPreview> parsedData)
        {
            var uow = _uowFactory.Create();
            try
            {
                var detailSvc = _sp.GetRequiredService<ItrxFTTHReconDetailService>();
                var masterSvc = _sp.GetRequiredService<IvwFTTHReconTelkomService>();

                var soList = parsedData.Select(x => x.SONumber).Distinct().ToList();
                var masterData = await masterSvc.GetListAsync(uow, x => soList.Contains(x.SONumber));
                var masterDict = masterData.ToDictionary(x => x.SONumber, x => x);

                foreach (var row in parsedData.Where(x => x.ValidationStatus == "PENDING"))
                {
                    if (!masterDict.ContainsKey(row.SONumber))
                    {
                        row.ValidationStatus = "INVALID";
                        row.ValidationMessage = "SONumber does not exist";
                        continue;
                    }

                    var dup = await detailSvc.GetCountAsync(uow,
                        x => x.SONumber == row.SONumber && x.Term == row.Term && x.HeaderID != row.ID && x.IsActive == true);

                    if (dup > 0)
                    {
                        row.ValidationStatus = "INVALID";
                        row.ValidationMessage = "SONumber with the same term has already been uploaded";
                        continue;
                    }

                    var overlap = await detailSvc.GetCountAsync(uow, x =>
                        x.SONumber == row.SONumber && x.HeaderID != row.ID && x.IsActive == true &&

                            row.StartInvoiceDate <= x.EndInvoiceDate &&
                            row.EndInvoiceDate >= x.StartInvoiceDate
                        
                    );

                    if (overlap > 0)
                    {
                        row.ValidationStatus = "INVALID";
                        row.ValidationMessage = "Billing period overlaps with existing data";
                        continue;
                    }

                    row.ValidationStatus = "VALID";
                    row.ValidationMessage = null;
                }

                return parsedData;
            }
            finally
            {
                await uow.RollbackAsync();
            }
        }

        public async Task<List<vmFTTHReconTelkomPreview>> ParseReconExcel(IFormFile file)
        {
            var result = new List<vmFTTHReconTelkomPreview>();
            var seenRow = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            ms.Position = 0;

            using var wb = new XLWorkbook(ms);
            var ws = wb.Worksheets.First();

            var mandatoryHeaders = new[]
            {
                "SONumber","SiteIDCustomer","SiteNameCustomer","Siro","Term","DocumentNumber",
                "StartInvoice Date","EndInvoiceDate","StartLeaseDate","EndLeaseDate",
                "BaseLeasePrice","ServicePrice","InflationAmount","AdditionalAmount",
                "DeductionAmount","PenaltyAmount","Amount"
            };

            var headerMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var lastCol = ws.Row(1).LastCellUsed()?.Address.ColumnNumber ?? 0;

            for (int col = 1; col <= lastCol; col++)
            {
                var name = ws.Cell(1, col).GetString().Replace("\u00A0", " ").Trim();
                if (!string.IsNullOrEmpty(name) && !headerMap.ContainsKey(name))
                    headerMap[name] = col;
            }

            foreach (var h in mandatoryHeaders)
                if (!headerMap.ContainsKey(h))
                    throw new Exception("Missing mandatory column(s) in uploaded file");

            var lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;
            if (lastRow < 2)
                return new List<vmFTTHReconTelkomPreview>
                {
                    new vmFTTHReconTelkomPreview { Success = false, Message = "Data upload is empty" }
                };

            string globalDocumentNumber = null;

            for (int row = 2; row <= lastRow; row++)
            {
                var soCell = ws.Cell(row, headerMap["SONumber"]);
                var so = soCell.Value.ToString().Trim();
                if (string.IsNullOrWhiteSpace(so)) continue;

                var docNumber = ws.Cell(row, headerMap["DocumentNumber"]).Value.ToString().Trim();

                if (globalDocumentNumber == null)
                    globalDocumentNumber = docNumber;
                else if (!string.Equals(globalDocumentNumber, docNumber, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(new vmFTTHReconTelkomPreview
                    {
                        SONumber = so,
                        ValidationStatus = "INVALID",
                        ValidationMessage = "Uploaded file contains different Document Numbers"
                    });
                    continue;
                }

                var termStr = ws.Cell(row, headerMap["Term"]).Value.ToString().Trim();
                var uniqueKey = $"{so}|{termStr}";
                if (seenRow.Contains(uniqueKey))
                {
                    result.Add(new vmFTTHReconTelkomPreview
                    {
                        SONumber = so,
                        ValidationStatus = "INVALID",
                        ValidationMessage = $"Duplicate SONumber + Term at row {row}"
                    });
                    continue;
                }
                seenRow.Add(uniqueKey);

                bool invalid = false;
                string errorMsg = "";

                DateTime? ParseDate(string header)
                {
                    var cell = ws.Cell(row, headerMap[header]);

                    if (cell.DataType == XLDataType.DateTime)
                        return cell.GetDateTime();

                    var raw = cell.GetString().Trim();
                    if (string.IsNullOrEmpty(raw)) return null;

                    if (!DateTime.TryParseExact(raw, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                    {
                        invalid = true;
                        errorMsg = "Invalid date format. Use YYYY-MM-DD";
                        return null;
                    }

                    return d;
                }

                decimal ParseDecimal(string header)
                {
                    var cell = ws.Cell(row, headerMap[header]);

                    if (cell.DataType == XLDataType.Number)
                        return Convert.ToDecimal(cell.GetDouble());

                    var raw = cell.GetString().Trim();
                    if (string.IsNullOrEmpty(raw)) return 0;

                    if (raw.Contains("."))
                    {
                        invalid = true;
                        errorMsg = "Invalid amount format. Use comma (,) as separator";
                        return 0;
                    }

                    raw = raw.Replace(",", ".");

                    if (!decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var v))
                    {
                        invalid = true;
                        errorMsg = "Invalid amount format. Use comma (,) as separator";
                        return 0;
                    }

                    return v;
                }

                var startInv = ParseDate("StartInvoice Date");
                var endInv = ParseDate("EndInvoiceDate");
                var startLease = ParseDate("StartLeaseDate");
                var endLease = ParseDate("EndLeaseDate");

                var service = ParseDecimal("ServicePrice");
                var inflation = ParseDecimal("InflationAmount");
                var additional = ParseDecimal("AdditionalAmount");
                var amount = ParseDecimal("Amount");

                result.Add(new vmFTTHReconTelkomPreview
                {
                    SONumber = so,
                    DocumentNumber = docNumber,
                    SiteIDCustomer = ws.Cell(row, headerMap["SiteIDCustomer"]).Value.ToString().Trim(),
                    SiteNameCustomer = ws.Cell(row, headerMap["SiteNameCustomer"]).Value.ToString().Trim(),
                    Siro = ws.Cell(row, headerMap["Siro"]).Value.ToString().Trim(),
                    Term = int.TryParse(termStr, out var t) ? t : 0,
                    StartInvoiceDate = startInv,
                    EndInvoiceDate = endInv,
                    StartLeaseDate = startLease,
                    EndLeaseDate = endLease,
                    BaseLeaseDate = null,
                    ServicePrice = service,
                    InflationAmount = inflation,
                    AdditionalAmount = additional,
                    Amount = amount,
                    ValidationStatus = invalid ? "INVALID" : "PENDING",
                    ValidationMessage = invalid ? errorMsg : null
                });
            }

            return result;
        }

        public async Task<bool> SubmitRecon(vmFTTHReconTelkomSubmit vm)
        {
            var uow = _uowFactory.Create();
            try
            {
                if (vm?.Header == null)
                    throw new Exception("Header is required");

                if (vm.Details == null || !vm.Details.Any())
                    throw new Exception("Details is empty");

                var headerSvc = _sp.GetRequiredService<ItrxFTTHReconHeaderService>();
                var detailSvc = _sp.GetRequiredService<ItrxFTTHReconDetailService>();
                var logSvc = _sp.GetRequiredService<ItrxFTTHReconLogService>();
                var masterSvc = _sp.GetRequiredService<IvwFTTHReconTelkomService>();

                //File Document SO
                var fileSO = vm.Header.FileSONumber;
                string folderPathSO = HostingHelper.GetFolderPathByEnvironment("RA", "FTTH");
                string fullFilePathSO = FileHelper.GenerateFilePath(folderPathSO, fileSO.FileName);

                await FileHelper.SaveFileAsync(fileSO, fullFilePathSO);

                string searchStringSO = Path.DirectorySeparatorChar + "RA" + Path.DirectorySeparatorChar;
                int areaIndexSO = fullFilePathSO.IndexOf(searchStringSO, StringComparison.OrdinalIgnoreCase);
                string relativePathSO = fullFilePathSO.Substring(areaIndexSO).Replace("\\", "/");

                if (!relativePathSO.StartsWith("/"))
                {
                    relativePathSO = "/" + relativePathSO;
                }

                //File Document Attachment
                var fileAtc = vm.Header.FileAttachment;
                string folderPathAtc = HostingHelper.GetFolderPathByEnvironment("RA", "FTTH");
                string fullFilePathAtc = FileHelper.GenerateFilePath(folderPathAtc, fileAtc.FileName);

                await FileHelper.SaveFileAsync(fileAtc, fullFilePathAtc);

                string searchStringAtc = Path.DirectorySeparatorChar + "RA" + Path.DirectorySeparatorChar;
                int areaIndexAtc = fullFilePathAtc.IndexOf(searchStringAtc, StringComparison.OrdinalIgnoreCase);
                string relativePathAtc = fullFilePathAtc.Substring(areaIndexAtc).Replace("\\", "/");

                if (!relativePathAtc.StartsWith("/"))
                {
                    relativePathAtc = "/" + relativePathAtc;
                }

                var header = new trxFTTHReconHeader
                {
                    DocumentNumber = vm.Header.DocumentNumber,
                    SubmissionType = vm.Header.SubmissionType,
                    mstRAFTTHStatusID = (int)RAFTTHStatus.WaitingReceivedByARD,
                    CustomerInvoiceID = vm.Header.CustomerInvoiceID,
                    CompanyInvoiceID = vm.Header.CompanyInvoiceID,
                    TotalValidatedRow = vm.Header.TotalValidatedRow,
                    TotalAmount = vm.Header.TotalAmount,
                    SONumberFileName = Path.GetFileName(fullFilePathSO),
                    SONumberFilePath = relativePathSO,
                    AttachmentFileName = Path.GetFileName(fullFilePathAtc),
                    AttachmentFilePath = relativePathAtc,
                    UploadRemark = vm.Header.UploadRemark,
                    IsActive = true,
                    CreatedDate = _dtNow,
                    CreatedBy = _user.UserId
                };

                await headerSvc.AddAsync(uow, header);
                await uow.SaveChangesAsync();

                long headerId = header.ID;

                var soList = vm.Details
                    .Select(x => x.SONumber)
                    .Distinct()
                    .ToList();

                var masterData = await masterSvc.GetListAsync(uow, x => soList.Contains(x.SONumber));
                var masterDict = masterData.ToDictionary(x => x.SONumber, x => x);

                var details = vm.Details.Select(d =>
                {
                    masterDict.TryGetValue(d.SONumber, out var masterRow);

                    return new trxFTTHReconDetail
                    {
                        HeaderID = headerId,
                        DocumentNumber = header.DocumentNumber,
                        SONumber = d.SONumber,
                        WOID = masterRow?.WOID,
                        SiteIDCustomer = d.SiteIDCustomer,
                        SiteNameCustomer = d.SiteNameCustomer,
                        RegionalID = d.RegionalID,
                        RegionalName = d.RegionalName,
                        ProvinceID = d.ProvinceID,
                        ProvinceName = d.ProvinceName,
                        CityID = d.CityID,
                        CityName = d.CityName,
                        Siro = d.Siro,
                        Term = d.Term,
                        StartInvoiceDate = d.StartInvoiceDate,
                        EndInvoiceDate = d.EndInvoiceDate,
                        StartLeaseDate = d.StartLeaseDate,
                        EndLeaseDate = d.EndLeaseDate,
                        //BaseLeaseDate = d.BaseLeaseDate,
                        ServicePrice = d.ServicePrice,
                        InflationAmount = d.InflationAmount,
                        AdditionalAmount = d.AdditionalAmount,
                        Amount = d.Amount,
                        ValidationStatus = d.ValidationStatus,
                        ValidationMessage = d.ValidationMessage,
                        CreatedDate = _dtNow
                    };
                }).ToList();

                await detailSvc.AddBulkAsync(uow, details);

                await logSvc.AddAsync(uow, new trxFTTHReconLog
                {
                    HeaderID = headerId,
                    mstRAFTTHStatusID = 0,
                    Remarks = vm.Header.UploadRemark,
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

        public async Task<bool> UpdateRecon(vmFTTHReconTelkomSubmit vm)
        {
            var uow = _uowFactory.Create();
            try
            {
                var headerSvc = _sp.GetRequiredService<ItrxFTTHReconHeaderService>();
                var detailSvc = _sp.GetRequiredService<ItrxFTTHReconDetailService>();
                var logSvc = _sp.GetRequiredService<ItrxFTTHReconLogService>();
                var masterSvc = _sp.GetRequiredService<IvwFTTHReconTelkomService>();

                var header = await headerSvc.GetByPKAsync(vm.Header.ID);

                header.mstRAFTTHStatusID = (int)RAFTTHStatus.WaitingReceivedByARD;
                header.CustomerInvoiceID = vm.Header.CustomerInvoiceID;
                header.CompanyInvoiceID = vm.Header.CompanyInvoiceID;
                header.UploadRemark = vm.Header.UploadRemark;
                header.UpdatedBy = _user.UserId;
                header.UpdatedDate = _dtNow;

                if (vm.Header.FileSONumber != null)
                {
                    var (fileName, relativePath) = await SaveFileAndGetPath(vm.Header.FileSONumber);
                    header.SONumberFileName = fileName;
                    header.SONumberFilePath = relativePath;
                    header.TotalValidatedRow = vm.Header.TotalValidatedRow;
                    header.TotalAmount = vm.Header.TotalAmount;
                }

                if (vm.Header.FileAttachment != null)
                {
                    var (fileName, relativePath) = await SaveFileAndGetPath(vm.Header.FileAttachment);
                    header.AttachmentFileName = fileName;
                    header.AttachmentFilePath = relativePath;
                }

                await headerSvc.UpdateAsync(uow, header);

                if (vm.Details != null)
                {
                    var soList = vm.Details.Select(x => x.SONumber).Distinct().ToList();

                    var masterData = await masterSvc.GetListAsync(uow, x => soList.Contains(x.SONumber));
                    var masterDict = masterData.ToDictionary(x => x.SONumber, x => x);

                    var existingDetails = await detailSvc.GetListAsync(uow, x => x.HeaderID == header.ID);
                    var existingDict = existingDetails.ToDictionary(x => x.SONumber, x => x);

                    var toAdd = new List<trxFTTHReconDetail>();
                    var toUpdate = new List<trxFTTHReconDetail>();

                    foreach (var d in vm.Details)
                    {
                        masterDict.TryGetValue(d.SONumber, out var masterRow);

                        if (existingDict.TryGetValue(d.SONumber, out var existingRow))
                        {
                            existingRow.WOID = masterRow?.WOID;
                            existingRow.SiteIDCustomer = d.SiteIDCustomer;
                            existingRow.SiteNameCustomer = d.SiteNameCustomer;
                            existingRow.RegionalID = d.RegionalID;
                            existingRow.RegionalName = d.RegionalName;
                            existingRow.ProvinceID = d.ProvinceID;
                            existingRow.ProvinceName = d.ProvinceName;
                            existingRow.CityID = d.CityID;
                            existingRow.CityName = d.CityName;
                            existingRow.Siro = d.Siro;
                            existingRow.Term = d.Term;
                            existingRow.StartInvoiceDate = d.StartInvoiceDate;
                            existingRow.EndInvoiceDate = d.EndInvoiceDate;
                            existingRow.StartLeaseDate = d.StartLeaseDate;
                            existingRow.EndLeaseDate = d.EndLeaseDate;
                            existingRow.ServicePrice = d.ServicePrice;
                            existingRow.InflationAmount = d.InflationAmount;
                            existingRow.AdditionalAmount = d.AdditionalAmount;
                            existingRow.Amount = d.Amount;
                            existingRow.ValidationStatus = d.ValidationStatus;
                            existingRow.UpdatedBy = _user.UserId;
                            existingRow.UpdatedDate = _dtNow;
                            toUpdate.Add(existingRow);
                        }
                        else
                        {
                            toAdd.Add(new trxFTTHReconDetail
                            {
                                HeaderID = header.ID,
                                DocumentNumber = header.DocumentNumber,
                                SONumber = d.SONumber,
                                WOID = masterRow?.WOID,
                                SiteIDCustomer = d.SiteIDCustomer,
                                SiteNameCustomer = d.SiteNameCustomer,
                                RegionalID = d.RegionalID,
                                RegionalName = d.RegionalName,
                                ProvinceID = d.ProvinceID,
                                ProvinceName = d.ProvinceName,
                                CityID = d.CityID,
                                CityName = d.CityName,
                                Siro = d.Siro,
                                Term = d.Term,
                                StartInvoiceDate = d.StartInvoiceDate,
                                EndInvoiceDate = d.EndInvoiceDate,
                                StartLeaseDate = d.StartLeaseDate,
                                EndLeaseDate = d.EndLeaseDate,
                                ServicePrice = d.ServicePrice,
                                InflationAmount = d.InflationAmount,
                                AdditionalAmount = d.AdditionalAmount,
                                Amount = d.Amount,
                                ValidationStatus = d.ValidationStatus,
                            });
                        }
                    }

                    var incomingSoNumbers = new HashSet<string>(soList);
                    var toDeactivate = existingDetails
                        .Where(x => !incomingSoNumbers.Contains(x.SONumber))
                        .ToList();

                    foreach (var row in toDeactivate)
                    {
                        row.IsActive = false;
                        row.UpdatedDate = _dtNow;
                        toUpdate.Add(row);
                    }

                    if (toAdd.Any()) await detailSvc.AddBulkAsync(uow, toAdd);
                    if (toUpdate.Any()) await detailSvc.UpdateBulkAsync(uow, toUpdate);
                }

                await logSvc.AddAsync(uow, new trxFTTHReconLog
                {
                    HeaderID = header.ID,
                    mstRAFTTHStatusID = 1,
                    Remarks = vm.Header.UploadRemark,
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

        private async Task<(string fileName, string relativePath)> SaveFileAndGetPath(IFormFile file)
        {
            string folderPath = HostingHelper.GetFolderPathByEnvironment("RA", "FTTH");
            string fullFilePath = FileHelper.GenerateFilePath(folderPath, file.FileName);
            await FileHelper.SaveFileAsync(file, fullFilePath);

            string searchString = Path.DirectorySeparatorChar + "RA" + Path.DirectorySeparatorChar;
            int areaIndex = fullFilePath.IndexOf(searchString, StringComparison.OrdinalIgnoreCase);
            string relativePath = fullFilePath.Substring(areaIndex).Replace("\\", "/");

            if (!relativePath.StartsWith("/"))
                relativePath = "/" + relativePath;

            return (Path.GetFileName(fullFilePath), relativePath);
        }

        public async Task<byte[]> ExportExcel(List<vmFTTHReconTelkomPreview> parsedData)
        {
            var data = await PreviewRecon(parsedData);

            var dt = new DataTable();
            dt.Columns.Add("Validation");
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
            dt.Columns.Add("Validation Message");

            foreach (var i in data)
            {
                var r = dt.NewRow();
                r["Validation"] = i.ValidationStatus;
                r["Document Number"] = i.DocumentNumber;
                r["SONumber"] = i.SONumber;
                r["Site ID Customer"] = i.SiteIDCustomer;
                r["Site Name Customer"] = i.SiteNameCustomer;
                r["Siro"] = i.Siro;
                r["Term"] = i.Term;
                r["Start Invoice Date"] = i.StartInvoiceDate?.ToString("yyyy-MM-dd");
                r["End Invoice Date"] = i.EndInvoiceDate?.ToString("yyyy-MM-dd");
                r["Start Lease Date"] = i.StartLeaseDate?.ToString("yyyy-MM-dd");
                r["End Lease Date"] = i.EndLeaseDate?.ToString("yyyy-MM-dd");
                r["Base Lease Date"] = i.BaseLeaseDate?.ToString("yyyy-MM-dd");
                r["Service Price"] = i.ServicePrice ?? 0;
                r["Inflation Amount"] = i.InflationAmount ?? 0;
                r["Additional Amount"] = i.AdditionalAmount ?? 0;
                r["Amount"] = i.Amount ?? 0;
                r["Validation Message"] = i.ValidationMessage;
                dt.Rows.Add(r);
            }

            return GenerateExcelBytes("Recon Preview", dt);
        }

        public async Task<byte[]> DownloadTemplate()
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("ReconTemplate");

            string[] headers = new[]
            {
                "SONumber",
                "SiteIDCustomer",
                "SiteNameCustomer",
                "Siro",
                "Term",
                "DocumentNumber",
                "StartInvoice Date",
                "EndInvoiceDate",
                "StartLeaseDate",
                "EndLeaseDate",
                "BaseLeasePrice",
                "ServicePrice",
                "InflationAmount",
                "AdditionalAmount",
                "DeductionAmount",
                "PenaltyAmount",
                "Amount"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = ws.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            ws.Range(1, 1, 1, headers.Length).SetAutoFilter();
            ws.SheetView.FreezeRows(1);

            for (int i = 1; i <= headers.Length; i++)
                ws.Column(i).AdjustToContents();

            ws.Column(7).Style.DateFormat.Format = "yyyy-mm-dd";
            ws.Column(8).Style.DateFormat.Format = "yyyy-mm-dd";
            ws.Column(9).Style.DateFormat.Format = "yyyy-mm-dd";
            ws.Column(10).Style.DateFormat.Format = "yyyy-mm-dd";
            ws.Column(11).Style.DateFormat.Format = "yyyy-mm-dd";

            ws.Column(12).Style.NumberFormat.Format = "#,##0.00";
            ws.Column(13).Style.NumberFormat.Format = "#,##0.00";
            ws.Column(14).Style.NumberFormat.Format = "#,##0.00";
            ws.Column(15).Style.NumberFormat.Format = "#,##0.00";
            ws.Column(16).Style.NumberFormat.Format = "#,##0.00";
            ws.Column(17).Style.NumberFormat.Format = "#,##0.00";

            ws.Range(2, 1, 2, headers.Length).Style.Fill.BackgroundColor = XLColor.LightYellow;

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return ms.ToArray();
        }

        private byte[] GenerateExcelBytes(string sheetName, DataTable dt)
        {
            using var wb = new XLWorkbook();
            wb.Worksheets.Add(dt, sheetName);
            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return ms.ToArray();
        }
    }
}
