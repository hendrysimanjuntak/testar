using ARSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwSubmitOperator", Schema = "dbo")]
    public class vwSubmitOperator : ITenantAwareEntity, IAuditableEntity
    {
        public long? ID { get; set; }
        public int? VerificationStatusID { get; set; }
        public string? VerificationStatus { get; set; }
        public string? InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string? InvoiceNonRevenue { get; set; }
        public string? TaxInvoiceNumber { get; set; }
        public string? CompanyInvoiceID { get; set; }
        public string? CompanyInvoice { get; set; }
        public string? CustomerInvoiceID { get; set; }
        public string? CustomerInvoice { get; set; }
        public decimal? TotalInvoice { get; set; }
        public DateTime? ChecklistDateByARData { get; set; }
        public DateTime? ChecklistDateByARCollection { get; set; }
        public string? Remarks { get; set; }
        public string? InvoiceCategoryID { get; set; }
        public string? InvoiceCategory { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
