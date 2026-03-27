using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.FIN.ARProcess
{
    public class vmARProcessRequestReceipt
    {
        public List<InvoicesReceiptData> Invoices { get; set; }
        public DateTime SubmitToCustomerDate { get; set; }
        public string PICInternalID { get; set; }
        public string? Remarks { get; set; }
        public decimal PenaltyAmount { get; set; }
        public IFormFile DocumentReceipt { get; set; }

        public class InvoicesReceiptData
        {
            public long InvoiceID { get; set; }
            public string InvoiceNumber { get; set; }
        }
    }
}
