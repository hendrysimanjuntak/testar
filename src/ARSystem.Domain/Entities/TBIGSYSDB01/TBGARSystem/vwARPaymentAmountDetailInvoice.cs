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
    [Table("vwARPaymentAmountDetailInvoice", Schema = "dbo")]
    public class vwARPaymentAmountDetailInvoice : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        public long ID { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? Currency { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? DPPAmount { get; set; }
        public decimal? VAT { get; set; }
        public string? PPHType { get; set; }
        public int? PPHTypeID { get; set; }
        public decimal? PPHAmount { get; set; }
        public decimal? PenaltyAfterTaxAmount { get; set; }
        public decimal? DealAmount { get; set; }
        public int? PartialPaid { get; set; }
        public decimal? BalanceInvoice { get; set; }
        public decimal? TotalInvoiceIncludeTax { get; set; }
        public bool? IsPPNExpired { get; set; }
        public decimal? PPNExpiredAmount { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
