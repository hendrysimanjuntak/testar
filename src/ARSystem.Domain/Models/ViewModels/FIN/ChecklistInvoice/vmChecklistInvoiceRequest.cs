using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.ViewModels.FIN.ChecklistInvoice
{
    public class vmChecklistInvoiceRequest
    {
        public List<InvoiceItem> Invoices { get; set; }
        public int CNTypeID { get; set; }
        public int CNDetailID { get; set; }
        public string customerInvoiceID { get; set; }
    }
    public class InvoiceItem
    {
        public long InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
    }
}
