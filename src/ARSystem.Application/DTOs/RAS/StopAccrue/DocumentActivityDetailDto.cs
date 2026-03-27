namespace ARSystem.Application.DTOs.RAS.StopAccrue
{
    public class DocumentActivityDetailDto
    {
        public int TrxStopAccrueID { get; set; }
        public string? Activity { get; set; }
        public int StatusID { get; set; }
        public string? Status { get; set; }
        public string? ApprovalRemarks { get; set; }
        public string? CreatedName { get; set; }
        public string? PositionName { get; set; }
        public string? CreatedDate { get; set; }
    }
}
