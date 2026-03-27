using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.FIN.ARPayment
{
    public class vmARPaymentRequestSingle
    {
        public long InvoiceID { get; set; }
        public string DocumentPayment { get; set; }
        public string CompanyCode { get; set; }
        //public string CustomerInvoice { get; set; }
        public string Currency { get; set; }
        public DateTime PaidDate { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RoundingAmount { get; set; }
        public decimal WAPUAmount { get; set; }
        public decimal RTGSAmount { get; set; }
        public decimal PenaltyAmount { get; set; }
        public bool IsPPNExpired { get; set; }
        public decimal PPNExpiredAmount { get; set; }
        public string PaymentType { get; set; }
        public int PPHTypeID { get; set; }
    }
}
