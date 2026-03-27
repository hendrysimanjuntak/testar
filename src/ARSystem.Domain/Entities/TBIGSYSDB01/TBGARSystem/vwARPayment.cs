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
    [Table("vwARPayment", Schema = "dbo")]
    public class vwARPayment : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        public long ID { get; set; }
        [StringLength(100)]
        public string? PaidStatus { get; set; }
        [StringLength(50)]
        public string? InvoiceNumber { get; set; }
        [StringLength(50)]
        public string? InvoiceTemp { get; set; }
        public DateTime? InvoiceDate { get; set; }
        [StringLength(100)]
        public string? InvoiceTermType { get; set; }
        [StringLength(20)]
        public string? CompanyInvoiceID { get; set; }
        [StringLength(20)]
        public string? CustomerInvoiceID { get; set; }
        public DateTime? ReceiptDateFromOperator { get; set; }
        public int? Aging { get; set; }
        [StringLength(30)]
        public string? PICInternal { get; set; }
        [StringLength(255)]
        public string? PPHType { get; set; }
        public decimal? LossPPNAmount { get; set; }
        public decimal? PenaltyAmount { get; set; }
        public decimal? TotalInvoice { get; set; }
        public int? MstCompanyGroupID { get ; set ; }
        public int? MstCompanyID { get ; set ; }
        public DateTime? CreatedDate { get ; set ; }
        public string? CreatedBy { get ; set ; }
        public DateTime? UpdatedDate { get ; set ; }
        public string? UpdatedBy { get ; set ; }
        public bool? IsActive { get ; set ; }
    }
}
