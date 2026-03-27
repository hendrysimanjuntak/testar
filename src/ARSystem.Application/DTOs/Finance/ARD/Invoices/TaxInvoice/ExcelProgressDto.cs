using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.DTOs.Finance.ARD.Invoices.TaxInvoice
{
    public class ExcelProgressDto
    {
        public int? TotalMasterColumn { get; set; }
        public int? FilledColumn { get; set; }
        public decimal? Percentage { get; set; }

        public List<string>? FilledColumns { get; set; } = new();
        public List<string>? EmptyColumns { get; set; } = new();
        public List<string>? MissingColumns { get; set; } = new();

        public List<string>? InvoiceNumber { get; set; } = new();
        public List<string>? InvoiceNumberExist { get; set; } = new();
        public List<string>? TaxInvoiceNumber { get; set; } = new();

        public decimal? ProgressCell { get; set; }       
        public decimal? ProgressInvoice { get; set; }    
        public decimal? FinalProgress { get; set; }      

        public int? TotalCell { get; set; }
        public int? FilledCell { get; set; }

    }
}
