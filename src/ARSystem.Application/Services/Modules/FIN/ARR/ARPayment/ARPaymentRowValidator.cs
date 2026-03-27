using ARSystem.Application.DTOs.FIN.ARPayment;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARR.ARPayment
{
    public class ARPaymentRowValidator
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly ARPaymentFieldValidator _fieldValidator;

        private const int BATCH_SIZE = 300;

        public ARPaymentRowValidator(
            IServiceScopeFactory scopeFactory,
            IUnitOfWorkFactory unitOfWorkFactory)
        {
            _scopeFactory = scopeFactory;
            _unitOfWorkFactory = unitOfWorkFactory;
            _fieldValidator = new ARPaymentFieldValidator();
        }

        #region MAIN PROCESS

        public async Task ValidateRows(
            DataTable table,
            BackgroundRunContext contextData,
            HashSet<string> duplicateInvoiceSet,
            HashSet<string> existingInvoiceSet,
            Dictionary<string, DocumentPaymentInfo> documentPaymentMap,
            ARPaymentValidationResultDto result,
            CancellationToken cancellationToken,
            IProgress<RealtimeProgressDto> realtimeProgress,
            string redisKey,
            int readExcelProgress,
            int collectInvoiceProgress,
            int dbCheckProgress,
            int rowValidateProgress)
        {
            int totalRows = table.Rows.Count;
            int rowIndex = 0;
            int totalBatch = (int)Math.Ceiling(totalRows / (double)BATCH_SIZE);
            var currentUser = contextData.User as CurrentUser;

            for (int b = 0; b < totalBatch; b++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var batchRows = table.AsEnumerable()
                    .Skip(b * BATCH_SIZE)
                    .Take(BATCH_SIZE)
                    .ToList();

                using var scope = _scopeFactory.CreateScope();
                using var uow = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

                SetupApplicationContext(scope, contextData, currentUser);

                var trxInvoiceService = scope.ServiceProvider.GetRequiredService<ItrxInvoiceService>();
                var trxInvoiceAmountService = scope.ServiceProvider.GetRequiredService<ItrxInvoiceAmountService>();

                foreach (var row in batchRows)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    rowIndex++;

                    var validationRow = await ValidateSingleRow(
                        row,
                        duplicateInvoiceSet,
                        existingInvoiceSet,
                        documentPaymentMap,
                        trxInvoiceService,
                        trxInvoiceAmountService,
                        uow);

                    result.Records.Add(validationRow);

                    var percent =
                        readExcelProgress +
                        collectInvoiceProgress +
                        dbCheckProgress +
                        ((rowIndex * rowValidateProgress) / totalRows);

                    realtimeProgress?.Report(new RealtimeProgressDto(
                        percent,
                        $"Validating row {rowIndex}/{totalRows}",
                        null));
                }
            }
        }

        #endregion

        #region SINGLE ROW VALIDATION

        private async Task<ARPaymentValidationRowDto> ValidateSingleRow(
            DataRow row,
            HashSet<string> duplicateInvoiceSet,
            HashSet<string> existingInvoiceSet,
            Dictionary<string, DocumentPaymentInfo> documentPaymentMap,
            ItrxInvoiceService trxInvoiceService,
            ItrxInvoiceAmountService trxInvoiceAmountService,
            IUnitOfWork uow)
        {
            var invoice = ARPaymentStringHelper
                .CleanString(row["InvoiceNumber"]?.ToString())
                .ToUpper();

            var documentPayment = ARPaymentStringHelper
                .CleanString(row["DocumentPayment"]?.ToString())
                .ToUpper();

            // Load invoice data first
            InvoiceData invoiceData = null;
            if (!string.IsNullOrWhiteSpace(invoice))
            {
                invoiceData = await GetInvoiceData(
                    invoice,
                    trxInvoiceService,
                    trxInvoiceAmountService,
                    uow);
            }

            // Basic validation
            var (status, message) = ValidateRowFields(
                row,
                invoice,
                documentPayment,
                duplicateInvoiceSet,
                existingInvoiceSet,
                documentPaymentMap);

            if (status == "Invalid")
            {
                var invalidRow = MapBaseRow(row, invoiceData);
                invalidRow.ValidationStatus = "Invalid";
                invalidRow.Message = message;
                return invalidRow;
            }

            // Validate invoice exists & status
            if (invoiceData == null || invoiceData.InvoiceID == 0)
            {
                return InvalidRow(invoice, documentPayment,
                    "Invoice Number is not found. Please input using Invoice Number exist");
            }

            if (invoiceData.mstARActivityStatusID != 24)
            {
                return InvalidRow(invoice, documentPayment,
                    "Invoice is not ready for payment", invoiceData,
                    invoiceData.InvoiceID);
            }

            // Total paid validation
            if (!documentPayment.Equals("OTHERS", StringComparison.OrdinalIgnoreCase))
            {
                var dpInfo = documentPaymentMap[documentPayment];
                var totalPaid = CalculateTotalPaidForValidation(row, invoiceData);

                if (totalPaid > dpInfo.ActualTotalPayment)
                {
                    return InvalidRow(invoice, documentPayment,
                        "Total Paid cannot be greater than the Document Payment Amount. " +
                        "Please adjust the Paid Amount or change the Document Payment", invoiceData,
                        invoiceData.InvoiceID);
                }
            }

            // Warning checks
            var warnings = new List<string>();

            if (IsPPHTypeMismatch(row, invoiceData))
            {
                warnings.Add($"PPH Type for Invoice Number {invoice} is different from the PPH Type generated at Create Invoice Menu");
            }

            if (IsPPNExpiredMismatch(row, invoiceData))
            {
                warnings.Add($"PPN Expired Type for Invoice Number {invoice} is different from the PPN Expired Type generated at Create Invoice Menu");
            }

            // Final calculation
            var calculation = CalculatePaymentAmounts(row, invoiceData);

            return new ARPaymentValidationRowDto
            {
                InvoiceID = invoiceData.InvoiceID,
                InvoiceNumber = invoice,
                DocumentPayment = documentPayment,
                CompanyCode = ARPaymentStringHelper.CleanString(row["CompanyCode"]?.ToString()),
                BankAccountNumber = ARPaymentStringHelper.CleanString(row["BankAccountNumber"]?.ToString()),
                PaidDate = ARPaymentDataParser.FormatPaidDate(row["PaidDate"]),
                PaidAmount = ARPaymentDataParser.ParseDecimal(row["PaidAmount"]),
                Rounding = ARPaymentDataParser.ParseDecimal(row["Rounding"]),
                WAPU = ARPaymentDataParser.ParseDecimal(row["WAPU"]),
                RTGS = ARPaymentDataParser.ParseDecimal(row["RTGS"]),
                Penalty = ARPaymentDataParser.ParseDecimal(row["Penalty"]),
                IsPPNExpired = invoiceData.IsPPNExpired,
                PPNExpiredAmount = invoiceData.PPNExpiredAmount ?? 0m,
                PPHType = invoiceData?.PPHID,
                PPHAmount = invoiceData.PPHAmount ?? 0m,
                TotalPaid = calculation.TotalPaid,
                Balance = calculation.Balance,
                PaidStatus = calculation.PaidStatus,
                DPPAmount = invoiceData.DppAmount ?? 0m,
                SubTotal = invoiceData.TotalInvoice ?? 0m,

                ValidationStatus = warnings.Any() ? "Warning" : "Valid",
                Message = string.Join("; ", warnings)
            };
        }

        #endregion

        #region BASIC FIELD VALIDATION

        private (string status, string message) ValidateRowFields(
            DataRow row,
            string invoice,
            string documentPayment,
            HashSet<string> duplicateInvoiceSet,
            HashSet<string> existingInvoiceSet,
            Dictionary<string, DocumentPaymentInfo> documentPaymentMap)
        {
            if (string.IsNullOrWhiteSpace(invoice))
                return ("Invalid", "Invoice Number is required");

            if (duplicateInvoiceSet.Contains(invoice))
                return ("Invalid", "Duplicate Invoice Number found. Please ensure all Invoice Number are unique!");

            if (!existingInvoiceSet.Contains(invoice))
                return ("Invalid", "Invoice Number is not found. Please input using Invoice Number exist");

            var paidDateObj = row["PaidDate"];
            var paidDateValidation = _fieldValidator.ValidatePaidDate(paidDateObj);
            if (!paidDateValidation.IsValid)
                return ("Invalid", paidDateValidation.Message);

            var numericValidation = _fieldValidator.ValidateNumericFields(row);
            if (!numericValidation.IsValid)
                return ("Invalid", numericValidation.Message);

            var ppnExpiredValidation = _fieldValidator.ValidatePPNIsExpired(row);
            if (!ppnExpiredValidation.IsValid)
                return ("Invalid", ppnExpiredValidation.Message);

            var pphValidation = _fieldValidator.ValidatePPHType(row);
            if (!pphValidation.IsValid)
                return ("Invalid", pphValidation.Message);

            if (string.IsNullOrWhiteSpace(documentPayment))
                return ("Invalid", "Document Payment is required");

            if (documentPayment.Equals("OTHERS", StringComparison.OrdinalIgnoreCase))
                return ("Valid", "");

            if (!documentPaymentMap.TryGetValue(documentPayment, out var dpInfo))
                return ("Invalid", "Document Payment is not found. Please input using Document Number exist");

            if (!DateTime.TryParseExact(
                    ARPaymentStringHelper.CleanString(row["PaidDate"]?.ToString()),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var paidDate))
            {
                return ("Invalid", "Invalid Paid Date value");
            }

            if (paidDate.Date != dpInfo.PaymentReceivedDate.Date)
            {
                return ("Invalid",
                    "No Document Payment found for the entered Paid Date. " +
                    "Please verify the Document Number and Paid Date.");
            }

            var companyCodeExcel = ARPaymentStringHelper.CleanString(row["CompanyCode"]?.ToString());
            var bankAccountExcel = ARPaymentStringHelper.CleanString(row["BankAccountNumber"]?.ToString());

            if (!string.Equals(companyCodeExcel, dpInfo.CompanyID, StringComparison.OrdinalIgnoreCase))
                return ("Invalid", "Company Code does not match the selected Document Payment");

            if (!string.Equals(bankAccountExcel, dpInfo.AccountNumber, StringComparison.OrdinalIgnoreCase))
                return ("Invalid", "Bank Account Number does not match the selected Document Payment");

            return ("Valid", "");
        }

        #endregion

        #region HELPERS & CALCULATIONS

        private static ARPaymentValidationRowDto InvalidRow(
            string invoice,
            string documentPayment,
            string message,
            InvoiceData invoiceData = null,
            long invoiceId = 0)
        {
            return new ARPaymentValidationRowDto
            {
                InvoiceID = invoiceId,
                InvoiceNumber = invoice,
                DocumentPayment = documentPayment,
                ValidationStatus = "Invalid",
                Message = message,
                PPHAmount = invoiceData?.PPHAmount ?? 0m,
                DPPAmount = invoiceData?.DppAmount ?? 0m,
                SubTotal = invoiceData?.TotalInvoice ?? 0m,
                IsPPNExpired = invoiceData?.IsPPNExpired,
                PPNExpiredAmount = invoiceData?.PPNExpiredAmount ?? 0m
            };
        }

        private bool IsPPHTypeMismatch(DataRow row, InvoiceData invoiceData)
        {
            if (!invoiceData.PPHID.HasValue)
                return false;

            int excelPPHType = ARPaymentDataParser.ParseInt(row["PPHType"]);
            return excelPPHType != invoiceData.PPHID.Value;
        }

        private bool IsPPNExpiredMismatch(DataRow row, InvoiceData invoiceData)
        {
            var ppnExpiredObj = row["PPNisExpired"];
            bool excelPPNExpired = false;

            if (ppnExpiredObj != null && ppnExpiredObj != DBNull.Value)
            {
                var ppnExpiredStr = ppnExpiredObj.ToString().Trim().ToLower();
                excelPPNExpired = ppnExpiredStr == "yes" ||
                                  ppnExpiredStr == "true" ||
                                  ppnExpiredStr == "1" ||
                                  ppnExpiredStr == "y";
            }

            bool dbPPNExpired = invoiceData.IsPPNExpired ?? false;
            return excelPPNExpired != dbPPNExpired;
        }

        private async Task<InvoiceData> GetInvoiceData(
            string invoice,
            ItrxInvoiceService trxInvoiceService,
            ItrxInvoiceAmountService trxInvoiceAmountService,
            IUnitOfWork uow)
        {
            if (string.IsNullOrWhiteSpace(invoice))
                return new InvoiceData();

            var inv = await trxInvoiceService
                .GetListAsIQueryable(uow)
                .AsNoTracking()
                .Where(x => x.InvoiceNumber == invoice)
                .Select(x => new InvoiceBasicData
                {
                    ID = x.ID,
                    MstARActivityStatusID = x.mstARActivityStatusID
                })
                .FirstOrDefaultAsync();

            if (inv == null)
                return new InvoiceData();

            var amount = await trxInvoiceAmountService
                .GetListAsIQueryable(uow)
                .AsNoTracking()
                .Where(x => x.trxInvoiceID == inv.ID)
                .Select(x => new InvoiceAmountData
                {
                    TotalInvoice = x.TotalInvoice,
                    PPNAmount = x.PPNAmount,
                    DPPAmount = x.DPPAmount,
                    PPHID = x.PPHID,
                    PPHAmount = x.PPHAmount,
                    IsPPNExpired = x.IsLossPPN,
                    PPNExpiredAmount = x.LossPPNAmount,
                    PenaltyAfterTax = x.PenaltyAmount
                })
                .FirstOrDefaultAsync();

            return new InvoiceData
            {
                InvoiceID = inv.ID,
                mstARActivityStatusID = inv.MstARActivityStatusID,
                TotalInvoice = amount?.TotalInvoice ?? 0m,
                PpnAmount = amount?.PPNAmount ?? 0m,
                DppAmount = amount?.DPPAmount ?? 0m,
                PPHID = amount?.PPHID,
                PPHAmount = amount?.PPHAmount ?? 0m,
                IsPPNExpired = amount?.IsPPNExpired,
                PPNExpiredAmount = amount?.PPNExpiredAmount ?? 0m,
                PenaltyAfterTax = amount?.PenaltyAfterTax ?? 0m
            };
        }

        private PaymentCalculationResult CalculatePaymentAmounts(DataRow row, InvoiceData invoiceData)
        {
            decimal pph = (invoiceData.TotalInvoice ?? 0m) *
                          ARPaymentDataParser.ParseInt(row["PPHType"]) / 100m;

            decimal totalPaid =
                ARPaymentDataParser.ParseDecimal(row["PaidAmount"]) +
                ARPaymentDataParser.ParseDecimal(row["Rounding"]) +
                ARPaymentDataParser.ParseDecimal(row["WAPU"]) +
                ARPaymentDataParser.ParseDecimal(row["RTGS"]) +
                ARPaymentDataParser.ParseDecimal(row["Penalty"]) +
                (invoiceData.PPNExpiredAmount ?? 0m) +
                (invoiceData.PenaltyAfterTax ?? 0m) +
                pph;

            decimal dealAmount = (invoiceData.TotalInvoice ?? 0m) +
                                (invoiceData.PpnAmount ?? 0m) - pph;

            decimal balance = dealAmount - totalPaid;

            string status =
                balance > 50 ? "PARTIAL" :
                balance < -50 ? "OVERPAID" :
                "FULL";

            return new PaymentCalculationResult
            {
                TotalPaid = totalPaid,
                Balance = balance,
                PaidStatus = status
            };
        }

        private decimal CalculateTotalPaidForValidation(DataRow row, InvoiceData invoiceData)
        {
            decimal pph = (invoiceData.TotalInvoice ?? 0m) *
                          ARPaymentDataParser.ParseInt(row["PPHType"]) / 100m;

            return
                ARPaymentDataParser.ParseDecimal(row["PaidAmount"]) +
                ARPaymentDataParser.ParseDecimal(row["Rounding"]) +
                ARPaymentDataParser.ParseDecimal(row["WAPU"]) +
                ARPaymentDataParser.ParseDecimal(row["RTGS"]) +
                ARPaymentDataParser.ParseDecimal(row["Penalty"]) +
                pph;
        }

        private void SetupApplicationContext(
            IServiceScope scope,
            BackgroundRunContext contextData,
            CurrentUser currentUser)
        {
            var appContext = scope.ServiceProvider.GetRequiredService<IApplicationContext>();
            appContext.SetRunContext(
                currentUser,
                contextData.CompanyGroupID,
                contextData.CompanyID,
                contextData.CompanyGroupName
            );
        }

        private ARPaymentValidationRowDto MapBaseRow(DataRow row, InvoiceData invoiceData = null)
        {
            return new ARPaymentValidationRowDto
            {
                InvoiceNumber = ARPaymentStringHelper.CleanString(row["InvoiceNumber"]?.ToString()),
                DocumentPayment = ARPaymentStringHelper.CleanString(row["DocumentPayment"]?.ToString()),
                CompanyCode = ARPaymentStringHelper.CleanString(row["CompanyCode"]?.ToString()),
                BankAccountNumber = ARPaymentStringHelper.CleanString(row["BankAccountNumber"]?.ToString()),
                PaidDate = ARPaymentDataParser.FormatPaidDate(row["PaidDate"]),
                PaidAmount = ARPaymentDataParser.ParseDecimal(row["PaidAmount"]),
                Rounding = ARPaymentDataParser.ParseDecimal(row["Rounding"]),
                WAPU = ARPaymentDataParser.ParseDecimal(row["WAPU"]),
                RTGS = ARPaymentDataParser.ParseDecimal(row["RTGS"]),
                Penalty = ARPaymentDataParser.ParseDecimal(row["Penalty"]),
                PPHType = invoiceData?.PPHID,
                IsPPNExpired = invoiceData?.IsPPNExpired,
                PPNExpiredAmount = invoiceData?.PPNExpiredAmount ?? 0m,
                PPHAmount = invoiceData?.PPHAmount ?? 0m,
                DPPAmount = invoiceData?.DppAmount ?? 0m,
                SubTotal = invoiceData?.TotalInvoice ?? 0m
            };
        }

        #endregion
    }

    #region Supporting Classes

    public class InvoiceData
    {
        public long InvoiceID { get; set; }
        public decimal? TotalInvoice { get; set; }
        public decimal? PpnAmount { get; set; }
        public decimal? DppAmount { get; set; }
        public decimal? PPHAmount { get; set; }
        public bool? IsPPNExpired { get; set; }
        public decimal? PPNExpiredAmount { get; set; }
        public decimal? PenaltyAfterTax { get; set; }
        public int? mstARActivityStatusID { get; set; }
        public int? PPHID { get; set; }
    }

    public class PaymentCalculationResult
    {
        public decimal TotalPaid { get; set; }
        public decimal Balance { get; set; }
        public string PaidStatus { get; set; }
    }

    public class InvoiceBasicData
    {
        public long ID { get; set; }
        public int? MstARActivityStatusID { get; set; }
    }

    public class InvoiceAmountData
    {
        public decimal? TotalInvoice { get; set; }
        public decimal? PPNAmount { get; set; }
        public decimal? DPPAmount { get; set; }
        public int? PPHID { get; set; }
        public decimal? PPHAmount { get; set; }
        public bool? IsPPNExpired { get; set; }
        public decimal? PPNExpiredAmount { get; set; }
        public decimal? PenaltyAfterTax { get; set; }
    }

    #endregion
}