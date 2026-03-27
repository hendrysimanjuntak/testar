using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models.Datatables.Dashboard.ReportInvoice
{
    public class dtReportInvoice : DataTablesRequest
    {
        public string? CompanyInvoice { get; set; }
        public string? CustomerInvoice { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public string? InvoiceNumber { get; set; }
    }
}
