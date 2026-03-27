using ARSystem.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxFinArrPenalty", Schema = "dbo")]
    public class trxFinArrPenalty : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        public int? trxFinArrFormulaPenaltyID { get; set; }

        [StringLength(50)]
        public string? InvNo { get; set; }
        [StringLength(50)]
        public string? InvPenalty { get; set; }

        [StringLength(20)]
        public string? CompanyID { get; set; }

        [StringLength(20)]
        public string? CustomerID { get; set; }

        public DateTime? ReceiptDate { get; set; }

        public DateTime? DueDate { get; set; }

        [StringLength(5)]
        public string? Aging { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal? SubTotal { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal? DPP { get; set; }

        public double? PercentagePenaltyToDPP { get; set; }

        public double? MaxPercentagePenaltyToDPP { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal? PenaltyAmount { get; set; }

        [StringLength(5)]
        public string? StatusID { get; set; }

        public DateTime? ReminderDate1 { get; set; }

        public DateTime? ReminderDate2 { get; set; }

        public DateTime? ReminderDate3 { get; set; }

        [StringLength(50)]
        public string? SPGenerate { get; set; }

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

