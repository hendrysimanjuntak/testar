using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ARPayment;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.ARPayment;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARR.ARPayment
{
    public class ARPaymentValidateEditService : IARPaymentValidateEditService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly IApplicationContext _applicationContext;
        private readonly CurrentUser _user;

        public ARPaymentValidateEditService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceProvider serviceProvider,
            IApplicationContext applicationContext)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _serviceProvider = serviceProvider;
            _applicationContext = applicationContext;
            _user = applicationContext.User;
        }

        public async Task<vmARPaymentEdit> ValidateEdit(vmARPaymentEdit post)
        {
            var uowAR = _unitOfWorkFactory.Create(
                ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

            post.ValidationStatus = "Valid";
            post.Message = string.Empty;
            var warningMessages = new List<string>();

            var isOthersDocumentPayment =
                string.Equals(post.DocumentPayment, "OTHERS", StringComparison.OrdinalIgnoreCase);

            // ================================
            // VALIDASI 1: PAID DATE
            // ================================
            if (!isOthersDocumentPayment)
            {
                if (post.PaidDate == default)
                {
                    post.ValidationStatus = "Invalid";
                    post.Message =
                        "Invalid Paid Date format. Required format: DD/MM/YYYY";
                    return post;
                }
            }

            // ================================
            // VALIDASI 2–7: DOCUMENT PAYMENT
            // ================================
            if (!isOthersDocumentPayment)
            {
                var documentPaymentService =
                    _serviceProvider.GetRequiredService<IvwDocumentPaymentService>();

                var documentPaymentData = documentPaymentService
                    .GetListAsIQueryable(uowAR)
                    .Where(x => x.DocumentPayment == post.DocumentPayment)
                    .Select(x => new
                    {
                        x.DocumentPayment,
                        x.PaymentReceivedDate,
                        x.ActualTotalPayment,
                        x.CompanyID,
                        x.AccountNumber
                    })
                    .FirstOrDefault();

                // ================================
                // VALIDASI 2: DOCUMENT PAYMENT EXIST
                // ================================
                if (documentPaymentData == null)
                {
                    post.ValidationStatus = "Invalid";
                    post.Message =
                        "Document Payment is not found. Please input using Document Number exist";
                    return post;
                }

                // ================================
                // VALIDASI 3: PAID DATE MATCH
                // ================================
                if (string.IsNullOrWhiteSpace(documentPaymentData.PaymentReceivedDate) ||
                    !DateTime.TryParseExact(
                        documentPaymentData.PaymentReceivedDate,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out var receivedDate) ||
                    receivedDate.Date != post.PaidDate.Date)
                {
                    post.ValidationStatus = "Invalid";
                    post.Message =
                        "No Document Payment found for the entered Paid Date. " +
                        "Please verify the Document Number and Paid Date.";
                    return post;
                }


                // ================================
                // VALIDASI 4: TOTAL PAID
                // ================================
                var totalPaid =
                    post.PaidAmount +
                    post.Rounding +
                    post.WAPU +
                    post.RTGS +
                    post.Penalty +
                    post.PPNExpiredAmount +
                    post.PPHAmount;

                var actualTotalPayment =
                    documentPaymentData.ActualTotalPayment.GetValueOrDefault();

                if (totalPaid > actualTotalPayment)
                {
                    post.ValidationStatus = "Invalid";
                    post.Message =
                        "Total Paid cannot be greater than the Document Payment Amount. " +
                        "Please adjust the Paid Amount or change the Document Payment";
                    return post;
                }

                // ================================
                // VALIDASI 5: COMPANY CODE
                // ================================
                if (!string.Equals(
                        documentPaymentData.CompanyID?.Trim(),
                        post.CompanyCode?.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                {
                    post.ValidationStatus = "Invalid";
                    post.Message =
                        "Company Code does not match the selected Document Payment";
                    return post;
                }

                // ================================
                // VALIDASI 6: BANK ACCOUNT NUMBER
                // ================================
                if (!string.Equals(
                        documentPaymentData.AccountNumber?.Trim(),
                        post.BankAccountNumber?.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                {
                    post.ValidationStatus = "Invalid";
                    post.Message =
                        "Bank Account Number does not match the selected Document Payment";
                    return post;
                }

                // =====================================================
                // ⚠️ VALIDASI 7 (WARNING): PPH TYPE MISMATCH
                // =====================================================
                var invoiceService =
                    _serviceProvider.GetRequiredService<ItrxInvoiceAmountService>();

                var invoiceData = invoiceService
                    .GetListAsIQueryable(uowAR)
                    .Where(x => x.trxInvoiceID == post.InvoiceID)
                    .Select(x => new
                    {
                        x.PPHID,
                        x.IsLossPPN
                    })
                    .FirstOrDefault();

                if (invoiceData != null)
                {
                    if (post.PPHType != invoiceData.PPHID)
                    {
                        warningMessages.Add(
                            $"PPH Type for Invoice Number {post.InvoiceNumber} is different from the PPH Type generated at Create Invoice Menu"
                        );
                    }

                    // =================================================
                    // ⚠️ VALIDASI 8 (WARNING): PPN EXPIRED MISMATCH
                    // =================================================
                    if (post.IsPPNExpired != invoiceData.IsLossPPN)
                    {
                        warningMessages.Add(
                            $"PPN Expired Type for Invoice Number {post.InvoiceNumber} is different from the PPN Expired Type generated at Create Invoice Menu"
                        );
                    }
                }
            }

            // ================================
            // FINAL STATUS
            // ================================
            if (warningMessages.Any())
            {
                post.ValidationStatus = "Warning";
                post.Message = string.Join(" | ", warningMessages);
            }

            return post;
        }
    }
}
