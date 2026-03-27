using ARSystem.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxBADownTimeCompany", Schema = "dbo")]
    public class trxBADownTimeCompany : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? ID { get; set; }

        public int? TrxBADownTimeID { get; set; }

        [StringLength(10)]
        public string? OperatorID { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? PenaltyAmount { get; set; }

        public DateTime? PenaltyPeriod { get; set; }

        [StringLength(100)]
        public string? Attachment { get; set; }
        [StringLength(100)]
        public string? InvNo { get; set; }

        [StringLength(200)]
        public string? Remarks { get; set; }
        public string? CompanyID { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
