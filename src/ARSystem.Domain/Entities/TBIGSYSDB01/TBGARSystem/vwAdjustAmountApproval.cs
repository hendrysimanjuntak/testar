using ARSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwAdjustAmountApproval", Schema = "dbo")]
    public class vwAdjustAmountApproval : ITenantAwareEntity, IAuditableEntity
    {
        public long No { get; set; }
        public long ID { get; set; }
        public string? SONumber { get; set; }
        public string? BapsType { get; set; }
        public DateTime? StartDateInvoice { get; set; }
        public decimal? InvoiceAmountCustom { get; set; }
        public decimal? InvoiceAmountCalculation { get; set; }
        public string? ActivityOwner { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
