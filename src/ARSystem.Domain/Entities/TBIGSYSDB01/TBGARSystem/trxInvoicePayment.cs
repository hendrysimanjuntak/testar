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
    [Table("trxInvoicePayment", Schema = "dbo")]
    public class trxInvoicePayment : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }
        public long trxInvoiceID { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? WAPU { get; set; }
        public decimal? RTGS { get; set; }
        public decimal? Penalty { get; set; }
        public decimal? Rounding { get; set; }
        public DateTime? PaidDate { get; set; }
        public string? DocumentPayment { get; set; }
        public int? MstCompanyGroupID { get ; set ; }
        public int? MstCompanyID { get ; set ; }
        public DateTime? CreatedDate { get ; set ; }
        public string? CreatedBy { get ; set ; }
        public DateTime? UpdatedDate { get ; set ; }
        public string? UpdatedBy { get ; set ; }
        public bool? IsActive { get ; set ; }
    }
}
