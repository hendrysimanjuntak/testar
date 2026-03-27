using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwHoldUnholdPenalty", Schema = "dbo")]
    public class vwHoldUnholdPenalty : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        public int ID { get; set; }

        [StringLength(50)]
        public string? InvNo { get; set; }

        [StringLength(50)]
        public string? InvNoPayment { get; set; }

        [StringLength(20)]
        public string? CompanyID { get; set; }

        [StringLength(20)]
        public string? CustomerID { get; set; }

        [StringLength(20)]
        public string? RequestType { get; set; }

        [StringLength(10)]
        public string? StatusID { get; set; }
        [StringLength(10)]
        public string? Status { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal? DPPAmount { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal? PenaltyAmount { get; set; }

        public double? PercentagePenaltyToDPP { get; set; }

        [StringLength(255)]
        public string? Reason { get; set; }

        [StringLength(255)]
        public string? PathAttachment { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
