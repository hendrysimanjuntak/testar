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
    [Table("trxRASplitBill", Schema = "dbo")]
    public class trxRASplitBill : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        public long? trxRABAPSValidationID { get; set; }
        public DateTime? StartDateFirstBill { get; set; }
        public DateTime? EndDateFirstBill { get; set; }
        public DateTime? StartDateLastBill { get; set; }
        public DateTime? EndDateLastBill { get; set; }
        public decimal? InvoiceAmountFirstBill { get; set; }
        public decimal? InvoiceAmountLastBill { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
