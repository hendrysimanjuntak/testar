using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwStopAccrueDashboardExportBySONumber", Schema = "dbo")]
    public class vwStopAccrueDashboardExportBySONumber
    {
        [Key]
        public long No { get; set; }
        public string? RequestNumber { get; set; }
        public string? SubmissionType { get; set; }
        public string? Status { get; set; }
        public string? CompanyName { get; set; }
        public string? SONumber { get; set; }
        public string? SiteName { get; set; }
        public string? CustomerID { get; set; }
        public string? TenantTypeCategory { get; set; }
        public DateTime? RFIDate { get; set; }
        public DateTime? RentalEndDate { get; set; }
        public DateTime? DismantleDate { get; set; }
        public decimal? RevenueAmount { get; set; }
        public decimal? AdjustmentRevenue { get; set; }
        public decimal? CapexAmount { get; set; }
        public string? Category { get; set; }
        public string? DetailName { get; set; }
        public string? RootCause { get; set; }
        public string? Remarks { get; set; }
        public string? RiskMitigation { get; set; }
        public string? ActivityPlan { get; set; }
        public decimal? CompensationAmount { get; set; }
        public string? PIC { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? StartEffectiveDate { get; set; }
        public DateTime? EndEffectiveDate { get; set; }
        public string? Initiator { get; set; }
        public string? Department { get; set; }
        public string? DirectorateCode { get; set; }
        public int? RequestStatus { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
