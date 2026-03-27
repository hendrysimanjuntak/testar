using ARSystem.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxFinArrHoldUnhold", Schema = "dbo")]
    public class trxFinArrHoldUnhold : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [StringLength(50)]
        public string? InvNo { get; set; }

        [StringLength(50)]
        public string? InvNoPayment { get; set; }

        [StringLength(20)]
        public string? CompanyID { get; set; }

        [StringLength(20)]
        public string? CustomerID { get; set; }

        [StringLength(5)]
        public string? StatusID { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal? DPPAmount { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal? PenaltyAmount { get; set; }

        public double? PercentagePenaltyToDPP { get; set; }

        public string? Reason { get; set; }

        [StringLength(255)]
        public string? AttachmentName { get; set; }

        [StringLength(20)]
        public string? RequestType { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(20)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [StringLength(20)]
        public string? UpdatedBy { get; set; }

        public int? MstCompanyGroupID { get; set; }

        public int? MstCompanyID { get; set; }

        public bool? IsActive { get; set; }
    }
}

