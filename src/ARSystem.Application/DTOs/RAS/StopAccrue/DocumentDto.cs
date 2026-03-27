namespace ARSystem.Application.DTOs.RAS.StopAccrue
{
    public class DocumentDto
    {
        public string? DateTimeNow { get; set; } = DateTime.Now.ToString("dd-MMM-yyyy");
        public string? SubmissionType { get; set; }
        public string? RequestNumber { get; set; }
        public int? CountSONumber { get; set; }
        public decimal? SumAdjustmentAccrue { get; set; }
        public decimal? SumRevenueAmount { get; set; }
        public int? RangeHold { get; set; }
        public string? HACMonth { get; set; }
        public int? HACYear { get; set; }
        public string? CFOName { get; set; }
        public string? PresDirName { get; set; }
        public List<DocumentPICDto>? PICData { get; set; }
        public DocumentActivityDto? Activity { get; set; }
        public List<DocumentSummaryDto>? Summary { get; set; }
        public decimal? SumBalance { get; set; }
        public decimal? SumAdjNeg { get; set; }
        public decimal? SumAdjPos { get; set; }
        public decimal? SumCapexAmount { get; set; }
        public decimal? SumCompensationAmount { get; set; }
    }
}
