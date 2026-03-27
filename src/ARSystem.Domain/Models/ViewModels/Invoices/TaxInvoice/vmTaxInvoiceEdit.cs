
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Domain.Models.ViewModels.Invoices.TaxInvoice
{
    public class vmTaxInvoiceEdit
    {
        public long? TaxInvoiceID { get; set; }
        public long? TaxInvoiceEditID { get; set; }
        public string? RequestNumber { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? TaxInvoiceNumber { get; set; }
        public DateTime? TaxInvoiceDate { get; set; }
        public string? TaxInvoiceDateString { get; set; }
        public string? Remarks { get; set; }
        public int? StatusApprovalID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public int? CompanyGroupID { get; set; }
        public int? CompanyID { get; set; }
        public bool? IsActive { get; set; }


        public List<long>? TaxInvoiceEditIDList { get; set; }
        public int? TotalApprove { get; set; }
        public int? TotalReject { get; set; }

        // Decision
        public string? Decision { get; set; }
        public string? Remark { get; set; }
    }
}
