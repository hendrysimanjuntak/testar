using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.OTCTsel;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FTTH.OTCTsel;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Globalization;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.FTTH.OTCTsel
{
    public class OTCTselCreateReconService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IOTCTselCreateReconService
    {
        private readonly CurrentUser _user = applicationContext.User;

        public async Task<IEnumerable<vmFTTHOTCTselPreview>> PreviewSONumber(vmFTTHOTCTSel vm)
        {
            var uow = unitOfWorkFactory.Create();

            try
            {
                if (vm == null || vm.Items == null || !vm.Items.Any())
                    throw new ArgumentException("Data upload is empty. Please upload a file that contains data");

                var result = new List<vmFTTHOTCTselPreview>();

                var eligibleSvc = serviceProvider.GetRequiredService<IvwFTTHOTCTselEligiblesService>();
                var trxDetailSvc = serviceProvider.GetRequiredService<ItrxFTTHOTCTselDetailService>();

                var items = vm.Items;

                var inputSONumbers = items
                    .Select(x => x.SONumber?.Trim())
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct()
                    .ToList();

                var duplicateInFile = items
                    .GroupBy(x => x.SONumber)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .ToHashSet();

                var eligibleList = await eligibleSvc.GetListAsync(x =>
                    inputSONumbers.Contains(x.SONumber)
                );

                var eligibleDict = eligibleList.ToDictionary(x => x.SONumber, x => x);

                var trxExisting = await trxDetailSvc.GetListAsync(x =>
                    inputSONumbers.Contains(x.SONumber)
                );

                var trxExistSet = trxExisting
                    .Select(x => x.SONumber)
                    .ToHashSet();

                var trxOverlapDict = trxExisting
                    .GroupBy(x => x.SONumber)
                    .ToDictionary(g => g.Key, g => g.ToList());

                foreach (var item in items)
                {
                    var preview = new vmFTTHOTCTselPreview
                    {
                        SONumber = item.SONumber,
                        CompanyInvoice = item.CompanyInvoice,
                        SiteIDCustomer = item.SiteIDCustomer,
                        SiteNameCustomer = item.SiteNameCustomer,
                        Siro = item.Siro,
                        Term = item.Term,
                        DocumentNumber = item.DocumentNumber,
                        StartInvoiceDateRaw = item.StartInvoiceDateRaw,
                        EndInvoiceDateRaw = item.EndInvoiceDateRaw,
                        StartLeaseDateRaw = item.StartLeaseDateRaw,
                        EndLeaseDateRaw = item.EndLeaseDateRaw,
                        BaseLeasePriceRaw = item.BaseLeasePriceRaw,
                        SalesFeeRaw = item.SalesFeeRaw,
                        MarketingFeeRaw = item.MarketingFeeRaw,
                        ManagementFeeRaw = item.ManagementFeeRaw,
                        DeductionAmountRaw = item.DeductionAmountRaw,
                        PenaltyAmountRaw = item.PenaltyAmountRaw,
                        TotalAmountRaw = item.TotalAmountRaw,
                        ValidationStatus = "VALID",
                        Message = ""
                    };

                    var so = item.SONumber?.Trim();

                    if (string.IsNullOrWhiteSpace(so))
                    {
                        preview.ValidationStatus = "INVALID";
                        preview.Message = "SONumber is required";
                        result.Add(preview);
                        continue;
                    }

                    if (duplicateInFile.Contains(so))
                    {
                        preview.ValidationStatus = "INVALID";
                        preview.Message = "Duplicate SONumber found. Please ensure all SONumbers are unique!";
                        result.Add(preview);
                        continue;
                    }

                    if (!eligibleDict.ContainsKey(so))
                    {
                        preview.ValidationStatus = "INVALID";
                        preview.Message = "SONumber not found. Please input using SONumber exist";
                        result.Add(preview);
                        continue;
                    }

                    if (trxExistSet.Contains(so))
                    {
                        preview.ValidationStatus = "INVALID";
                        preview.Message = "SONumber has been used. Please use another SONumber!";
                        result.Add(preview);
                        continue;
                    }

                    if (!DateTime.TryParse(item.StartInvoiceDateRaw, out DateTime startInv) ||
                        !DateTime.TryParse(item.EndInvoiceDateRaw, out DateTime endInv))
                    {
                        preview.ValidationStatus = "INVALID";
                        preview.Message = "Invalid date format. Please use the correct date format (e.g. YYYY-MM-DD)";
                        result.Add(preview);
                        continue;
                    }

                    if (endInv < startInv)
                    {
                        preview.ValidationStatus = "INVALID";
                        preview.Message = "End billing date must be later than start billing date";
                        result.Add(preview);
                        continue;
                    }

                    if (!TryParseMoney(item.TotalAmountRaw, out decimal totalAmount))
                    {
                        preview.ValidationStatus = "INVALID";
                        preview.Message = "Invalid amount format. Please use comma for thousands and two decimal places! (e.g. 1,000,000.00)";
                        result.Add(preview);
                        continue;
                    }

                    if (trxOverlapDict.TryGetValue(so, out var trxList))
                    {
                        var overlap = trxList.Any(x =>
                            startInv <= x.EndInvoiceDate &&
                            endInv >= x.StartInvoiceDate
                        );

                        if (overlap)
                        {
                            preview.ValidationStatus = "INVALID";
                            preview.Message = "Billing period overlaps with an existing billed period. Please select a different date range";
                            result.Add(preview);
                            continue;
                        }
                    }

                    preview.StartInvoiceDate = startInv;
                    preview.EndInvoiceDate = endInv;
                    preview.TotalAmount = totalAmount;

                    if (TryParseMoney(item.BaseLeasePriceRaw, out var baseLease)) preview.BaseLeasePrice = baseLease;
                    if (TryParseMoney(item.SalesFeeRaw, out var salesFee)) preview.SalesFee = salesFee;
                    if (TryParseMoney(item.MarketingFeeRaw, out var marketingFee)) preview.MarketingFee = marketingFee;
                    if (TryParseMoney(item.ManagementFeeRaw, out var managementFee)) preview.ManagementFee = managementFee;
                    if (TryParseMoney(item.DeductionAmountRaw, out var deduction)) preview.DeductionAmount = deduction;
                    if (TryParseMoney(item.PenaltyAmountRaw, out var penalty)) preview.PenaltyAmount = penalty;

                    if (DateTime.TryParse(item.StartLeaseDateRaw, out var startLease)) preview.StartLeaseDate = startLease;
                    if (DateTime.TryParse(item.EndLeaseDateRaw, out var endLease)) preview.EndLeaseDate = endLease;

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

        public async Task<bool> SubmitOTCTsel(vmFTTHOTCTselSubmit vm)
        {
            var uow = unitOfWorkFactory.Create();

            try
            {
                if (vm == null)
                    throw new Exception("Request is null");

                if (vm.Details == null || !vm.Details.Any())
                    throw new Exception("Details empty");

                var headerSvc = serviceProvider.GetRequiredService<ItrxFTTHOTCTselHeaderService>();
                var detailSvc = serviceProvider.GetRequiredService<ItrxFTTHOTCTselDetailService>();
                var logSvc = serviceProvider.GetRequiredService<ItrxFTTHOTCTselLogService>();

                var details = vm.Details;

                var header = await BuildHeader(details);

                await headerSvc.AddAsync(uow, header);
                await uow.SaveChangesAsync();

                long headerId = header.ID;

                foreach (var d in details)
                {
                    d.HeaderID = headerId;
                    d.CreatedDate = DateTime.Now;
                    d.CreatedBy = _user.UserId;
                }

                await detailSvc.AddBulkAsync(uow, details);

                var log = new trxFTTHOTCTselLog
                {
                    HeaderID = headerId,
                    Activity = header.Status,
                    Remarks = header.Remarks,
                    ActivityDate = DateTime.Now,
                    ActivityOwner = _user.UserId
                };

                await logSvc.AddAsync(uow, log);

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

        public async Task<byte[]> ExportExcel(vmFTTHOTCTSel vmFTTHOTCTSel)
        {
            var data = await PreviewSONumber(vmFTTHOTCTSel);

            var dt = new DataTable();

            dt.Columns.Add("Validation");
            dt.Columns.Add("SONumber");
            dt.Columns.Add("Company Invoice");
            dt.Columns.Add("Site ID Customer");
            dt.Columns.Add("Site Name Customer");
            dt.Columns.Add("Siro");
            dt.Columns.Add("Term");
            dt.Columns.Add("Document Number");
            dt.Columns.Add("Start Invoice Date");
            dt.Columns.Add("End Invoice Date");
            dt.Columns.Add("Start Lease Date");
            dt.Columns.Add("End Lease Date");
            dt.Columns.Add("Base Lease Price");
            dt.Columns.Add("Sales Fee");
            dt.Columns.Add("Marketing Fee");
            dt.Columns.Add("Management Fee");
            dt.Columns.Add("Deduction Amount");
            dt.Columns.Add("Penalty Amount");
            dt.Columns.Add("Total Amount");

            foreach (var item in data)
            {
                var row = dt.NewRow();

                row["Validation"] = item.ValidationStatus ?? "";
                row["SONumber"] = item.SONumber ?? "";
                row["Company Invoice"] = item.CompanyInvoice ?? "";
                row["Site ID Customer"] = item.SiteIDCustomer ?? "";
                row["Site Name Customer"] = item.SiteNameCustomer ?? "";
                row["Siro"] = item.Siro ?? "";
                row["Term"] = item.Term?.ToString() ?? "";
                row["Document Number"] = item.DocumentNumber ?? "";

                row["Start Invoice Date"] = item.StartInvoiceDate?.ToString("dd-MMM-yyyy") ?? "";
                row["End Invoice Date"] = item.EndInvoiceDate?.ToString("dd-MMM-yyyy") ?? "";
                row["Start Lease Date"] = item.StartLeaseDate?.ToString("dd-MMM-yyyy") ?? "";
                row["End Lease Date"] = item.EndLeaseDate?.ToString("dd-MMM-yyyy") ?? "";

                row["Base Lease Price"] = item.BaseLeasePrice ?? 0;
                row["Sales Fee"] = item.SalesFee ?? 0;
                row["Marketing Fee"] = item.MarketingFee ?? 0;
                row["Management Fee"] = item.ManagementFee ?? 0;
                row["Deduction Amount"] = item.DeductionAmount ?? 0;
                row["Penalty Amount"] = item.PenaltyAmount ?? 0;
                row["Total Amount"] = item.TotalAmount ?? 0;

                dt.Rows.Add(row);
            }

            return GenerateExcelBytes("OTC TSEL Preview", dt);
        }

        public async Task<byte[]> DownloadTemplate()
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Reconcile OTC Tsel");

            string[] headers = new[]
            {
                "SONumber",
                "Siro",
                "Term",
                "DocumentNumber",
                "StartInvoiceDate",
                "EndInvoiceDate",
                "StartLeaseDate",
                "EndLeaseDate",
                "BaseLeasePrice",
                "DeductionAmount",
                "PenaltyAmount",
                "TotalAmount",
                "CompanyInvoice",
                "SiteIDCustomer",
                "SiteNameCustomer",
                "SalesFee",
                "MarketingFee",
                "ManagementFee",
            };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = ws.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            ws.Range(1, 1, 1, headers.Length).SetAutoFilter();
            ws.SheetView.FreezeRows(1);

            for (int i = 1; i <= headers.Length; i++)
                ws.Column(i).AdjustToContents();

            ws.Column(5).Style.DateFormat.Format = "yyyy-mm-dd";
            ws.Column(6).Style.DateFormat.Format = "yyyy-mm-dd";
            ws.Column(7).Style.DateFormat.Format = "yyyy-mm-dd";
            ws.Column(8).Style.DateFormat.Format = "yyyy-mm-dd";

            ws.Column(9).Style.NumberFormat.Format = "#,##0.00";
            ws.Column(10).Style.NumberFormat.Format = "#,##0.00";
            ws.Column(11).Style.NumberFormat.Format = "#,##0.00";
            ws.Column(12).Style.NumberFormat.Format = "#,##0.00";
            ws.Column(16).Style.NumberFormat.Format = "#,##0.00";
            ws.Column(17).Style.NumberFormat.Format = "#,##0.00";
            ws.Column(18).Style.NumberFormat.Format = "#,##0.00";

            var specialColor = XLColor.FromArgb(142, 169, 219);
            var defaultColor = XLColor.FromArgb(221, 235, 247);

            for (int col = 1; col <= headers.Length; col++)
            {
                var headerCell = ws.Cell(1, col);
                headerCell.Style.Fill.BackgroundColor = col >= 1 && col <= 15 ? specialColor : defaultColor;
            }

            ws.Cell(2, 1).Value = "xxxxxxxxxxxxxx";
            ws.Cell(2, 2).Value = "0";
            ws.Cell(2, 3).Value = 1;
            ws.Cell(2, 4).Value = "xxxx";
            ws.Cell(2, 5).Value = "YYYY-MM-DD";
            ws.Cell(2, 6).Value = "YYYY-MM-DD";
            ws.Cell(2, 7).Value = "YYYY-MM-DD";
            ws.Cell(2, 8).Value = "YYYY-MM-DD";
            ws.Cell(2, 9).Value = 1000000.00;
            ws.Cell(2, 10).Value = 0.00;
            ws.Cell(2, 11).Value = 0.00;
            ws.Cell(2, 12).Value = 1000000.00;
            ws.Cell(2, 13).Value = "INV-XXXXX";
            ws.Cell(2, 14).Value = "";
            ws.Cell(2, 15).Value = "";
            ws.Cell(2, 16).Value = 0.00;
            ws.Cell(2, 17).Value = 0.00;
            ws.Cell(2, 18).Value = 0.00;

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return ms.ToArray();
        }

        public async Task<vmFTTHOTCTSel> ParseOTCTselExcel(IFormFile file)
        {
            var vm = new vmFTTHOTCTSel();

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            ms.Position = 0;

            using var workbook = new XLWorkbook(ms);
            var ws = workbook.Worksheets.First();

            var lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;

            if (lastRow < 2)
                throw new Exception("Excel contains no data");

            if (lastRow > 1001)
                throw new Exception("Maximum 1000 rows allowed");

            for (int row = 2; row <= lastRow; row++)
            {
                if (string.IsNullOrWhiteSpace(ws.Cell(row, 1).GetString()))
                    continue;

                vm.Items.Add(new vmFTTHOTCTSel.Item
                {
                    SONumber = ws.Cell(row, 1).GetString().Trim(),
                    Siro = ws.Cell(row, 2).GetString(),
                    Term = int.TryParse(ws.Cell(row, 3).GetString(), out int t) ? t : null,
                    DocumentNumber = ws.Cell(row, 4).GetString(),
                    StartInvoiceDateRaw = ws.Cell(row, 5).GetString(),
                    EndInvoiceDateRaw = ws.Cell(row, 6).GetString(),
                    StartLeaseDateRaw = ws.Cell(row, 7).GetString(),
                    EndLeaseDateRaw = ws.Cell(row, 8).GetString(),
                    BaseLeasePriceRaw = ws.Cell(row, 9).GetString(),
                    DeductionAmountRaw = ws.Cell(row, 10).GetString(),
                    PenaltyAmountRaw = ws.Cell(row, 11).GetString(),
                    TotalAmountRaw = ws.Cell(row, 12).GetString(),
                    CompanyInvoice = ws.Cell(row, 13).GetString(),
                    SiteIDCustomer = ws.Cell(row, 14).GetString(),
                    SiteNameCustomer = ws.Cell(row, 15).GetString(),
                    SalesFeeRaw = ws.Cell(row, 16).GetString(),
                    MarketingFeeRaw = ws.Cell(row, 17).GetString(),
                    ManagementFeeRaw = ws.Cell(row, 18).GetString(),
                });
            }

            if (!vm.Items.Any())
                throw new Exception("No valid data found");

            return vm;
        }

        private async Task<trxFTTHOTCTselHeader> BuildHeader(List<trxFTTHOTCTselDetail> details)
        {
            if (details == null || !details.Any())
                throw new Exception("Details empty");

            var requestNumber = await GenerateRequestNumber();

            return new trxFTTHOTCTselHeader
            {
                Status = "Waiting Received by ARD",
                RequestNumber = requestNumber,
                CompanyInvoice = details.First().CompanyInvoice,
                TotalSONumber = details.Select(x => x.SONumber).Distinct().Count(),
                Remarks = "Auto Generated OTC TSEL Reconcile",
                SubmittedDate = DateTime.Now,
                SubmittedBy = _user.UserId,
                CreatedDate = DateTime.Now,
                CreatedBy = _user.UserId
            };
        }

        private async Task<string> GenerateRequestNumber()
        {
            var now = DateTime.Now;
            var romanMonth = ToRoman(now.Month);
            var yearShort = now.ToString("yy");

            var headerSvc = serviceProvider.GetRequiredService<ItrxFTTHOTCTselHeaderService>();

            var count = await headerSvc.GetCountAsync(x =>
                x.CreatedDate.Month == now.Month &&
                x.CreatedDate.Year == now.Year &&
                x.RequestNumber.StartsWith("TSEL/REQ/"));

            var next = count + 1;

            return $"TSEL/REQ/{next:D4}/{romanMonth}/{yearShort}";
        }

        private string ToRoman(int month)
        {
            string[] roman =
            {
                "", "I", "II", "III", "IV", "V", "VI",
                "VII", "VIII", "IX", "X", "XI", "XII"
            };

            return roman[month];
        }

        private static bool TryParseMoney(string raw, out decimal value)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(raw))
                return false;

            raw = raw.Trim();

            if (decimal.TryParse(raw, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value))
                return true;

            if (decimal.TryParse(raw, NumberStyles.Any, new CultureInfo("en-US"), out value))
                return true;

            return false;
        }

        private byte[] GenerateExcelBytes(string sheetName, DataTable dt)
        {
            using var workbook = new XLWorkbook();
            workbook.Worksheets.Add(dt, sheetName);
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}
