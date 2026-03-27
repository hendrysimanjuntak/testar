using System.Globalization;
using System.Text.RegularExpressions;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using ARSystem.Infrastructure.Data;
using ClosedXML.Excel;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.StopAccrue
{
    public class StopAccrueUpdateAmountService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider) : IStopAccrueValidateSONumberService
    {
        public async Task<List<vmStopAccrueAmountPreview>> ValidateAmount(IEnumerable<IXLRangeRow> rows, int requestTypeID, string TenantTypeCategory)
        {
            List<vmStopAccrueAmountPreview> previewResult = new List<vmStopAccrueAmountPreview>();
            string errorMessage = string.Empty;
            foreach (var row in rows)
            {
                vmStopAccrueAmountPreview preview = new vmStopAccrueAmountPreview();
                string eSONumber = row.Cell(1).GetString();
                string eRevenueAmount = row.Cell(2).GetString();
                string eAdjustmentRevenue = row.Cell(3).GetString();
                string eCompensationAmount = row.Cell(4).GetString();
                preview = pValidateFormat(eSONumber, eRevenueAmount, eAdjustmentRevenue, eCompensationAmount);
                previewResult.Add(preview);
            }

            if (previewResult.Any(p => !string.IsNullOrWhiteSpace(p.ErrorMessage)))
            {
                return previewResult;
            }
            pCheckDuplicate(previewResult);
            await pCheckRequestedSONumber(previewResult);

            var masterListSONumber = await serviceProvider.GetRequiredService<IvwStopAccrueSiteService>().GetListAsync(filter: f => previewResult.Select(s => s.SONumber).Contains(f.SoNumber)).ConfigureAwait(false);
            var capexAmountList = await serviceProvider.GetRequiredService<IstgStopAccrueCapexService>().GetListAsync(filter: f => previewResult.Select(s => s.SONumber).Contains(f.SONumber)).ConfigureAwait(false);
            var masterSONumberSet = new HashSet<string>(masterListSONumber.Select(m => m.SoNumber), StringComparer.OrdinalIgnoreCase);
            var soNumberExceptions = await serviceProvider.GetRequiredService<ItrxSONumbExceptionDetailService>().GetListAsync(filter: f => previewResult.Select(s => s.SONumber).Contains(f.SONumber)).ConfigureAwait(false);
            var exceptionID = soNumberExceptions.Select(e => e.SONumbExceptionID).Distinct().ToList();
            var soNumberExceptionHDR = await serviceProvider.GetRequiredService<ItrxSONumbExceptionService>().GetListAsync(filter: f => exceptionID.Contains(f.ID)).ConfigureAwait(false);
            var approvedSONumbException = soNumberExceptionHDR.Where(m => m.StatusID == 4).Select(m => m.ID).ToList();
            var approvedSONumbers = soNumberExceptions.Where(e => approvedSONumbException.Contains(e.SONumbExceptionID)).Select(e => e.SONumber).Distinct().ToList();
            var pendingOrRejectedExceptionIDs = soNumberExceptionHDR.Where(m => m.StatusID != 4).Select(m => m.ID).ToList();
            var pendingOrRejectedSONumbers = soNumberExceptions.Where(e => pendingOrRejectedExceptionIDs.Contains(e.SONumbExceptionID))
                .Select(e => e.SONumber)
                .Distinct()
                .ToList();
            var exceptionStatusLookup = soNumberExceptions
                .Join(soNumberExceptionHDR,
                      detail => detail.SONumbExceptionID,
                      header => header.ID,
                      (detail, header) => new { detail.SONumber, header.StatusID })
                .GroupBy(x => x.SONumber)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(x => x.StatusID).First().StatusID
                );
            var validatedSONumb = (from p in previewResult
                                   join m in masterListSONumber on p.SONumber equals m.SoNumber into tempSONumb
                                   from s in tempSONumb.DefaultIfEmpty()
                                   join cl in capexAmountList on p.SONumber equals cl.SONumber into tempCapex
                                   from c in tempCapex.DefaultIfEmpty()
                                   join ex in soNumberExceptions on p.SONumber equals ex.SONumber into tempException
                                   from e in tempException.DefaultIfEmpty()
                                   select new vmStopAccrueAmountPreview
                                   {
                                       ID = p.ID,
                                       TrxStopAccrueID = p.TrxStopAccrueID,
                                       SONumber = p.SONumber,
                                       RevenueAmount = p.RevenueAmount,
                                       CapexAmount = c?.AmountCapex ?? 0,
                                       AdjustmentRevenue = p.AdjustmentRevenue,
                                       CompensationAmount = p.CompensationAmount,
                                       SiteID = s?.SiteID,
                                       SiteName = s?.SiteName,
                                       CompanyID = s?.CompanyID,
                                       CustomerID = s?.CustomerID,
                                       Product = s?.Product,
                                       RFIDone = s?.RFIDone,
                                       DismantleDate = s?.DismantleDate,
                                       ErrorMessage = p.ErrorMessage += GetErrorMessage(
                                           p.SONumber,
                                           s,
                                           e,
                                           requestTypeID,
                                           approvedSONumbers,
                                           pendingOrRejectedSONumbers,
                                           exceptionStatusLookup,
                                           masterSONumberSet
                                       ),
                                       WarningMessage = p.WarningMessage
                                   }).ToList();

            return validatedSONumb;
        }
        string GetErrorMessage(
            string soNumber,
            dynamic masterData,
            dynamic exceptionData,
            int requestTypeID,
            List<string> approvedSONumbers,
            List<string> pendingOrRejectedSONumbers,
            Dictionary<string, int?> exceptionStatusLookup,
            HashSet<string> masterSONumberSet)
        {
            if (!masterSONumberSet.Contains(soNumber))
            {
                return "SONumber is not exist in MasterList";
            }

            if (requestTypeID == 1)
            {
                if (pendingOrRejectedSONumbers.Contains(soNumber))
                {
                    int status = (int)(exceptionStatusLookup.ContainsKey(soNumber) ? exceptionStatusLookup[soNumber] : 0);
                    string statusText = GetStatusText(status);
                    return $"SONumber is in exception with status {statusText}. Only approved exceptions are allowed";
                }
                if (masterData?.DismantleDate == null)
                {
                    if (exceptionData?.SONumber == null)
                    {
                        return "Dismantle Date is empty in MasterList";
                    }
                    if (!approvedSONumbers.Contains(soNumber))
                    {
                        return "Dismantle Date is empty in MasterList and SONumber exception is not approved yet";
                    }
                }
            }

            return string.Empty;
        }
        string GetStatusText(int statusID)
        {
            return statusID switch
            {
                1 => "Draft",
                2 => "Requested",
                3 => "Rejected",
                4 => "Approved",
                _ => "Unknown"
            };
        }

        private vmStopAccrueAmountPreview pValidateFormat(string eSONumber, string eRevenueAmount, string eAdjustmentRevenue, string eCompensationAmount)
        {
            vmStopAccrueAmountPreview preview = new vmStopAccrueAmountPreview();
            string errorMessage = string.Empty;

            preview.SONumber = eSONumber;

            if (!string.IsNullOrWhiteSpace(eRevenueAmount))
            {
                if (decimal.TryParse(eRevenueAmount, out var parsedValue))
                {
                    preview.RevenueAmount = parsedValue;
                }
                else
                {
                    errorMessage += "Accrue Revenue must be a valid number.\n";
                }
            }
            else
            {
                errorMessage += "Accrue Revenue cannot be empty. \n";
            }

            if (!string.IsNullOrWhiteSpace(eAdjustmentRevenue))
            {
                if (decimal.TryParse(eAdjustmentRevenue, out var parsedValue))
                {
                    preview.AdjustmentRevenue = parsedValue;
                }
                else
                {
                    errorMessage += "Adjustment Amount must be a valid number.\n";
                }
            }
            else
            {
                errorMessage += "Adjustment Amount cannot be empty. \n";
            }

            if (!string.IsNullOrWhiteSpace(eCompensationAmount))
            {
                if (decimal.TryParse(eCompensationAmount, out var parsedValue))
                {
                    preview.CompensationAmount = parsedValue;
                }
                else
                {
                    errorMessage += "Compensation Amount must be a valid number.\n";
                }
            }
            else
            {
                preview.CompensationAmount = 0;
            }
            preview.ErrorMessage = errorMessage;
            return preview;

        }
        private async Task pCheckRequestedSONumber(List<vmStopAccrueAmountPreview> previewResult)
        {
            var SONumbList = previewResult.Select(x => x.SONumber).ToList();
            var uploadedSONumber = await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaSONumberService>().GetListAsync(filter: f => SONumbList.Contains(f.SONumber)).ConfigureAwait(false);
            if (uploadedSONumber.Any())
            {
                var request = await serviceProvider.GetRequiredService<ItrxStopAccrueService>().GetListAsync(filter: f => uploadedSONumber.Select(u => u.TrxStopAccrueID).Contains(f.ID)).ConfigureAwait(false);
                var requestNumberData = (from upload in uploadedSONumber
                                         join req in request on upload.TrxStopAccrueID equals req.ID
                                         select new { upload.SONumber, req.RequestNumber })
                                           .GroupBy(x => x.SONumber)
                                           .ToDictionary(
                                               g => g.Key,
                                               g => g.Select(x => x.RequestNumber).ToList()
                                           );
                foreach (var item in previewResult)
                {
                    if (requestNumberData.TryGetValue(item.SONumber, out var requestNumber))
                    {
                        var joined = string.Join(", ", requestNumber);
                        item.WarningMessage += $"SONumber already requested with Number : {joined}\n";
                    }
                }
            }
        }
        private void pCheckDuplicate(List<vmStopAccrueAmountPreview> previewResult)
        {
            var duplicateKeys = previewResult
                                .GroupBy(p => p.SONumber)
                                .Where(g => g.Count() > 1)
                                .Select(g => g.Key)
                                .ToHashSet();
            previewResult
                .Where(p => duplicateKeys.Contains(p.SONumber))
                .ToList()
                .ForEach(p => p.ErrorMessage += "Duplicate SO Number");
        }

        public async Task<List<vmStopAccrueAmountPreview>> ValidateSONumb(IEnumerable<IXLRangeRow> rows)
        {
            List<vmStopAccrueAmountPreview> previewResult = new List<vmStopAccrueAmountPreview>();
            string errorMessage = string.Empty;
            foreach (var row in rows)
            {
                vmStopAccrueAmountPreview preview = new vmStopAccrueAmountPreview();
                string eSONumber = row.Cell(1).GetString();
                string eDismantleDate = row.Cell(2).GetString();
                string eRemarks = row.Cell(3).GetString();
                preview = pValidateFormatSONumb(eSONumber, eDismantleDate, eRemarks);
                previewResult.Add(preview);
            }

            if (previewResult.Any(p => !string.IsNullOrWhiteSpace(p.ErrorMessage)))
            {
                return previewResult;
            }
            pCheckDuplicate(previewResult);
            await pCheckRequestedSONumber(previewResult);

            var masterListSONumber = await serviceProvider.GetRequiredService<IvwStopAccrueSiteService>().GetListAsync(filter: f => previewResult.Select(s => s.SONumber).Contains(f.SoNumber)).ConfigureAwait(false);
            var capexAmountList = await serviceProvider.GetRequiredService<IstgStopAccrueCapexService>().GetListAsync(filter: f => previewResult.Select(s => s.SONumber).Contains(f.SONumber)).ConfigureAwait(false);
            var soNumberExceptions = await serviceProvider.GetRequiredService<ItrxSONumbExceptionDetailService>().GetListAsync(filter: f => previewResult.Select(s => s.SONumber).Contains(f.SONumber)).ConfigureAwait(false);
            var exceptionID = soNumberExceptions.Select(e => e.SONumbExceptionID).Distinct().ToList();
            var soNumberExceptionHDR = await serviceProvider.GetRequiredService<ItrxSONumbExceptionService>().GetListAsync(filter: f => exceptionID.Contains(f.ID)).ConfigureAwait(false);
            var approvedSONumbException = soNumberExceptionHDR.Where(m => m.StatusID == 4).Select(m => m.ID).ToList();
            var requestedSONumbException = soNumberExceptionHDR.Where(m => m.StatusID == 2).Select(m => m.ID).ToList();
            var validatedSONumb = (from p in previewResult
                                   join m in masterListSONumber on p.SONumber equals m.SoNumber into tempSONumb
                                   from s in tempSONumb.DefaultIfEmpty()
                                   join cl in capexAmountList on p.SONumber equals cl.SONumber into tempCapex
                                   from c in tempCapex.DefaultIfEmpty()
                                   select new vmStopAccrueAmountPreview
                                   {
                                       ID = p.ID,
                                       TrxStopAccrueID = p.TrxStopAccrueID,
                                       SONumber = p.SONumber,
                                       RevenueAmount = p.RevenueAmount,
                                       CapexAmount = c?.AmountCapex ?? 0,
                                       AdjustmentRevenue = p.AdjustmentRevenue,
                                       CompensationAmount = p.CompensationAmount,
                                       SiteID = s?.SiteID,
                                       SiteName = s?.SiteName,
                                       CompanyID = s?.CompanyID,
                                       CustomerID = s?.CustomerID,
                                       Product = s?.Product,
                                       RFIDone = s?.RFIDone,
                                       DismantleDate = s?.DismantleDate,
                                       DismantleDateException = p.DismantleDate,
                                       Remarks = p?.Remarks,
                                       ErrorMessage = p.ErrorMessage +=
                                       (s?.SoNumber == null ? "SONumber is not exist in MasterList"
                                       : soNumberExceptions.Any(e => e.SONumber == p.SONumber && requestedSONumbException.Contains((int)e.SONumbExceptionID))
                                        ? "SONumber already requested"
                                       : ""),
                                       WarningMessage = p.WarningMessage
                                   }).ToList();
            var withoutDismantleDate = validatedSONumb
                .Where(x => x.DismantleDate == null
                && !soNumberExceptions.Any(e => e.SONumber == x.SONumber
                && approvedSONumbException.Contains((int)e.SONumbExceptionID))).ToList();
            return withoutDismantleDate;
        }
        private vmStopAccrueAmountPreview pValidateFormatSONumb(string eSONumber, string eDismantleDate, string eRemarks)
        {
            vmStopAccrueAmountPreview preview = new vmStopAccrueAmountPreview();
            string errorMessage = string.Empty;

            preview.SONumber = eSONumber;
            preview.Remarks = eRemarks;

            if (!string.IsNullOrWhiteSpace(eDismantleDate))
            {
                eDismantleDate = eDismantleDate.Trim()
        .Replace("\r", "")
        .Replace("\n", "")
        .Replace("\t", "");

                // Regex untuk validasi manual format dd/MM/yyyy
                var dateRegex = new Regex(@"^\d{2}/\d{2}/\d{4}$");

                DateTime parsedDate;

                if (dateRegex.IsMatch(eDismantleDate) &&
                    DateTime.TryParseExact(eDismantleDate, "dd/MM/yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                {
                    preview.DismantleDate = parsedDate;
                }
                else if (DateTime.TryParse(eDismantleDate, out parsedDate))
                {
                    // fallback: parsing normal, kalau misal Excel ubah jadi 11/4/2025 (MM/dd/yyyy)
                    preview.DismantleDate = parsedDate;
                }
                else
                {
                    errorMessage += $"Dismantle Date '{eDismantleDate}' must be a valid date (format: DD/MM/YYYY).\n";
                }
            }

            preview.ErrorMessage = errorMessage;
            return preview;

        }
    }
}
