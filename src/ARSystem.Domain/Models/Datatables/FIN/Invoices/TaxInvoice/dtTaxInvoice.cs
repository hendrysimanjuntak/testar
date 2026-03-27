using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.Datatables.FIN.Invoices.TaxInvoice
{ 
    public class dtTaxInvoice : DataTablesRequest
    {
        public string? InvoiceNumber { get; set; }
        public string? TaxInvoiceNumber { get; set; }
        public int? StatusApprovalID { get; set; }


        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? DateFromString { get; set; }
        public string? DateToString { get; set; }

        public long? trxTaxInvoiceID { get; set; }
        public string? TaxInvoiceIDString { get; set; }
        
        //File
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public string? ContentType { get; set; }
    }
}
