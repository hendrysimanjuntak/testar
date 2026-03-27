using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwReconcileInputTsel", Schema = "dbo")]
    public class vwReconcileInputTsel : ITenantAwareEntity, IAuditableEntity
    {
        // =========================
        // Primary & Identity
        // =========================
        public long? ID { get; set; }

        // =========================
        // Tenant / Site Information
        // =========================
        public string? SONumber { get; set; }
        public string? SiteID { get; set; }
        public string? SiteName { get; set; }
        public string? SiteIDCustomer { get; set; }
        public string? SiteNameCustomer { get; set; }
        public string? CompanyAsset { get; set; }
        public string? CustomerAsset { get; set; }

        // =========================
        // Company / Customer
        // =========================
        public string? CompanyInv { get; set; }
        public string? CustomerInv { get; set; }
        public int? MstCompanyGroupID { get; set; }
        public int? MstCompanyID { get; set; }

        // =========================
        // Reconcile & BAPS
        // =========================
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
        public string? FOLength { get; set; }
        public string? Region { get; set; }
        public string? Province { get; set; }
        public string? Residence { get; set; }
        public string? Address { get; set; }

        // =========================
        // Invoice / Contract
        // =========================
        public string? InitialPONumber { get; set; }
        public string? InvoiceType { get; set; }
        public string? MLANumber { get; set; }
        public int? Term { get; set; }

        public DateTime? StrartLeaseDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public DateTime? InvoiceStrartDate { get; set; }
        public DateTime? InvoiceEndDate { get; set; }

        // =========================
        // Additional Information
        // =========================
        public string? LineOA { get; set; }
        public string? LineOAReff { get; set; }
        public string? RegionalCustomer { get; set; }
        public string? SOW { get; set; }
        public string? POReffTSEL { get; set; }
        public string? KeteranganPLN { get; set; }
        public string? KeteranganMBP { get; set; }

        // =========================
        // Commercial
        // =========================
        public string? Invoice { get; set; }
        public DateTime? BaseLeaseDate { get; set; }
        public decimal? BaseLeasePrice { get; set; }
        public decimal? Additional { get; set; }
        public decimal? Inflation { get; set; }
        public decimal? Service { get; set; }
        public decimal? Deduction { get; set; }
        public decimal? Penalty { get; set; }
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
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsActive { get; set; }

    }

}
