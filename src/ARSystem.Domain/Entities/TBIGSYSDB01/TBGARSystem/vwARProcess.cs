using ARSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwARProcess", Schema = "dbo")]
    public class vwARProcess : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        public long ID { get; set; }
        public int? StatusReceiptID { get; set; }
        public string? StatusReceipt { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? InvoiceTemp { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public int? mstInvoiceTermTypeID { get; set; }
        public string? InvoiceTermType { get; set; }
        public int? InvoiceNonRevenue { get; set; }
        public string? TaxInvoiceNumber { get; set; }
        public string? CompanyInvoiceID { get; set; }
        public string? CompanyInvoice { get; set; }
        public string? CustomerInvoiceID { get; set; }
        public string? CustomerInvoice { get; set; }
        public decimal? TotalInvoice { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public string? ReceiptBy { get; set; }
        public DateTime? ChecklistDateByARCollection { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
