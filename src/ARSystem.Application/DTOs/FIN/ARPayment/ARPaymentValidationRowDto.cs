using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.DTOs.FIN.ARPayment
{
    public class ARPaymentValidationRowDto
    {
        public long InvoiceID { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public string DocumentPayment { get; set; } = string.Empty;
        public string CompanyCode { get; set; } = string.Empty;
        public string BankAccountNumber { get; set; } = string.Empty;
        public string PaidDate { get; set; } = string.Empty;
        public decimal PaidAmount { get; set; }
        public decimal Rounding { get; set; }
        public decimal WAPU { get; set; }
        public decimal RTGS { get; set; }
        public decimal Penalty { get; set; }
        public bool? IsPPNExpired { get; set; }
        public decimal? PPNExpiredAmount { get; set; }
        public int? PPHType { get; set; }
        public decimal PPHAmount { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal Balance { get; set; }
        public string PaidStatus { get; set; }
        public decimal DPPAmount { get; set; }
        public decimal SubTotal { get; set; }
        public string ValidationStatus { get; set; } = "Valid";
        public string Message { get; set; } = string.Empty;
        public bool IsValid => ValidationStatus == "Valid";
    }
}
