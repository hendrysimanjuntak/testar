using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.FIN.SubmitOperator
{
    public class vmSubmitOperatorRequest
    {
        public List<Invoices> Invoices { get; set; }
        public string customerInvoiceID { get; set; }
        public int Status { get; set; }
        public string Remarks { get; set; }
    }
    public class Invoices
    {
        public long? InvoiceId { get; set; }
        public string? InvoiceNumber { get; set; }
    }
}
