using System;
using System.Collections.Generic;

namespace ARSystem.Domain.Models.ViewModels.FIN.ARPayment
{
    public class vmARPaymentRequestBulky
    {
        public string Remarks { get; set; }

        public List<vmARPaymentRequestBulkyDetail> Records { get; set; }
    }

    public class vmARPaymentRequestBulkyDetail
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
        public bool? IsPPNExpired { get; set; }
        public decimal PPNExpiredAmount { get; set; }
        public int PPHType { get; set; }
        public decimal PPHAmount { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal Balance { get; set; }
        public string PaidStatus { get; set; }
        public decimal DPPAmount { get; set; }
        public decimal SubTotal { get; set; }
    }
}
