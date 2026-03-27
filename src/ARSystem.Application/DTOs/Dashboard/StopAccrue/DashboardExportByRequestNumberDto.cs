namespace ARSystem.Application.DTOs.Dashboard.StopAccrue
{
    public class DashboardExportByRequestNumberDto
    {
        public int? trxStopAccrueID { get; set; }
        public string? RequestNumber { get; set; }
        public string? SubmitRequest { get; set; }
        public string? DivHeadVerification { get; set; }
        public string? ChiefVerification { get; set; }
        public string? RequestRevision { get; set; }
        public string? ApprovalPICRootCause { get; set; }
        public string? ApprovalChiefRootCause { get; set; }
        public string? RevisionRootCause { get; set; }
        public string? ChiefSOWRecommendation { get; set; }
        public string? ApprovalPanelling_1 { get; set; }
        public string? ApprovalPanelling_2 { get; set; }
        public string? ApprovalPanelling_3 { get; set; }
        public string? ApprovalPanelling_4 { get; set; }
        public string? PanellingRevision { get; set; }
        public string? Finish { get; set; }
        public int? TotalLT { get; set; }
        public bool? IsChange { get; set; }
    }
}
