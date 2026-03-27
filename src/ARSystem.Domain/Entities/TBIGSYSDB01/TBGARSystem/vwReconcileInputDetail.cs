using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwReconcileInputDetail", Schema = "dbo")]
    public class vwReconcileInputDetail : ITenantAwareEntity, IAuditableEntity
    {
        // =========================
        // Primary
        // =========================
        public long? HeaderID { get; set; }
        public long? ID { get; set; }

        // =========================
        // Site / Tenant
        // =========================
        [StringLength(30)]
        public string? SONumber { get; set; }

        [StringLength(50)]
        public string? SiteID { get; set; }

        [StringLength(255)]
        public string? SiteName { get; set; }

        [StringLength(50)]
        public string? SiteIDCustomer { get; set; }

        [StringLength(100)]
        public string? SiteNameCustomer { get; set; }

        [StringLength(50)]
        public string? CompanyAsset { get; set; }

        [StringLength(20)]
        public string? CustomerAsset { get; set; }

        // =========================
        // Company / Customer
        // =========================
        [StringLength(50)]
        public string? CompanyInv { get; set; }

        [StringLength(20)]
        public string? CustomerInv { get; set; }

        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }

        // =========================
        // Reconcile & BAPS
        // =========================
        [StringLength(20)]
        public string? BAPSType { get; set; }

        public int? Siro { get; set; }
        public DateTime? SubmitReconcileDate { get; set; }
        public DateTime? RFIDate { get; set; }
        public DateTime? BAUKDate { get; set; }
        public int? ReconcileStatus { get; set; }
        public int? Batch { get; set; }

        // =========================
        // Location
        // =========================
        [StringLength(30)]
        public string? FOLength { get; set; }

        [StringLength(20)]
        public string? Region { get; set; }

        [StringLength(20)]
        public string? Province { get; set; }

        [StringLength(20)]
        public string? Residence { get; set; }

        [StringLength(20)]
        public string? Address { get; set; }

        // =========================
        // Invoice / Contract
        // =========================
        [StringLength(100)]
        public string? InitialPONumber { get; set; }

        [StringLength(30)]
        public string? InvoiceType { get; set; }

        [StringLength(100)]
        public string? MLANumber { get; set; }

        public int? Term { get; set; }

        public DateTime? StartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public DateTime? InvoiceStartDate { get; set; }
        public DateTime? InvoiceEndDate { get; set; }

        // =========================
        // Additional Info
        // =========================
        [StringLength(50)]
        public string? LineOA { get; set; }

        [StringLength(50)]
        public string? LineOAReff { get; set; }

        [StringLength(50)]
        public string? RegionalCustomer { get; set; }

        [StringLength(50)]
        public string? SOW { get; set; }

        [StringLength(50)]
        public string? POReffTSEL { get; set; }

        [StringLength(255)]
        public string? KeteranganPLN { get; set; }

        [StringLength(255)]
        public string? KeteranganMBP { get; set; }

        // =========================
        // Commercial
        // =========================
        [Column(TypeName = "decimal(9,2)")]
        public decimal? InvoiceAmount { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? BaseLeaseAmount { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? AdditionalAmount { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? InflationAmount { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? ServiceAmount { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? TotalProrate { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? DeductionAmount { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? PenaltyAmount { get; set; }

        [Column(TypeName = "decimal(9,2)")]
        public decimal? CustomTotalProrate { get; set; }

        // =========================
        // Period
        // =========================
        public int? RecurringYear { get; set; }
        public int? Quarter { get; set; }
        public int? ProductType { get; set; }
        public DateTime? StartInvDate { get; set; }
        public DateTime? EndInvDate { get; set; }

        // =========================
        // Audit
        // =========================
        public DateTime? CreatedDate { get; set; }

        [StringLength(30)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [StringLength(30)]
        public string? UpdatedBy { get; set; }

        public bool? IsActive { get; set; }
    }
}
