using ARSystem.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("trxReconcileAmount", Schema = "dbo")]
    public class trxReconcileAmount : ITenantAwareEntity, IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        public long? trxReconcileID { get; set; }

        // ===== Amount Section =====
        [Column(TypeName = "decimal(9,2)")]
        public decimal? InvoiceAmount { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? AdditionalAmount { get; set; }

        [StringLength(3)]
        public string? AdditionalCurrency { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? InflationAmount { get; set; }

        [StringLength(3)]
        public string? InflationCurrency { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? DeductionAmount { get; set; }

        [StringLength(3)]
        public string? DeductionCurrency { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? PenaltySlaAmount { get; set; }

        [StringLength(3)]
        public string? PenaltySlaCurrency { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? ServicePrice { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? CustomProrateAmount { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? BaseLeasePrice { get; set; }

        [StringLength(3)]
        public string? ServiceCurrency { get; set; }

        [StringLength(3)]
        public string? BaseLeaseCurrency { get; set; }

        // ===== Company =====
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }

        // ===== Audit =====
        public DateTime? CreatedDate { get; set; }

        [StringLength(30)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [StringLength(30)]
        public string? UpdatedBy { get; set; }

        public bool? IsActive { get; set; }
    }
}
