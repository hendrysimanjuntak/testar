using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.FIN.ReceiptDateFromCustomer
{
    public class SubmitValidReceiptDateRequest
    {
        [Required]
        [MinLength(1)]
        public List<SubmitValidInvoiceItem> Invoices { get; set; }
    }

    public class SubmitValidInvoiceItem
    {
        [Required]
        public string InvoiceNumber { get; set; }

        [Required]
        public DateTime ReceiptDateFromCustomer { get; set; }
    }
}
