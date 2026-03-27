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
    [Table("vwReportInvoice", Schema = "dbo")]
    public class vwReportInvoice : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        public long ID { get; set; }
        [StringLength(100)]
        public string? ActivityStatusName { get; set; }
        [StringLength(50)]
        public string? InvoiceNumber { get; set; }
        [Required]
        [StringLength(1000)]
        public string TransactionText { get; set; } = null!;
        [Required]
        public DateTime TransactionDate { get; set; }
        [StringLength(6)]
        public string? Currency { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? TotalInvoice { get; set; }
        [StringLength(20)]
        public string? CompanyInvoice { get; set; }
        [StringLength(20)]
        public string? CustomerInvoice { get; set; }
        [Required]
        [StringLength(5)]
        public string InvoiceCategory { get; set; } = null!;
        [StringLength(50)]
        public string? TaxInvoiceNumber { get; set; }
        public DateTime? TaxInvoiceDate { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
