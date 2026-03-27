namespace ARSystem.Application.DTOs.RAS.StopAccrue
{
    public class DocumentSummaryDto
    {
        public int? TrxStopAccrueID { get; set; }
        public string? SONumber { get; set; }
        public string? SiteID { get; set; }
        public string? SiteName { get; set; }
        public string? Operator { get; set; }
        public string? Company { get; set; }
        public string? STIP { get; set; }
        public decimal? TenancyWeight { get; set; }
        public DateTime? DismantleDate { get; set; }
        public string? TenantType { get; set; }
        public DateTime? RFIDate { get; set; }
        public DateTime? EndLeaseDate { get; set; }
        public decimal? AcrrueBalance { get; set; }
        public decimal? AdjustmentNegative { get; set; }
        public decimal? AdjustmentPositive { get; set; }
        public string? CategoryCase { get; set; }
        public string? RootCause { get; set; }
        public string? RiskMitigation { get; set; }
        public string? ActivityPlan { get; set; }
        public string? Requestor { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public decimal? CapexAmount { get; set; }
        public decimal? CompensationAmount { get; set; }
        public string? Attachment { get; set; }
        public string? PIC { get; set; }
    }
}
