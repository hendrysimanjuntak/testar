using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.FIN.ARPayment
{
    public class vmARPaymentEdit
    {
        public long InvoiceID { get; set; }
        public string InvoiceNumber { get; set; }
        public string DocumentPayment { get; set; }
        public string CompanyCode { get; set; }
        public string BankAccountNumber { get; set; }
        public DateTime PaidDate { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal Rounding { get; set; }
        public decimal WAPU { get; set; }
        public decimal RTGS { get; set; }
        public decimal Penalty { get; set; }
        public decimal PPHAmount { get; set; }
        public int PPHType { get; set; }
        public bool IsPPNExpired { get; set; }
        public decimal PPNExpiredAmount { get; set; }
        public string ValidationStatus { get; set; }
        public string RowKey { get; set; }
        public string? Message { get; set; }
    }
}
