using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.OTCTsel;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FTTH.OTCTsel;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Globalization;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.FTTH.OTCTsel
{
    public class OTCTselDetailService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IOTCTselDetailService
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

        public async Task<bool> SaveDetail(vmFTTHOTCTselSubmit vm)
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

    }
}
