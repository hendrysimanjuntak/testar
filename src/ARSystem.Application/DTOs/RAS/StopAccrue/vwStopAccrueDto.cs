namespace ARSystem.Application.DTOs.RAS.StopAccrue
{
    public class vwStopAccrueDto
    {
        public int ID { get; set; }
        public string RequestNumber { get; set; }
        public string InitiatiorID { get; set; }
        public string InitiatorName { get; set; }
        public string DepartementCode { get; set; }
        public string? ActivityOwnerID { get; set; }
        public string? ActivityOwner { get; set; }
        public int SubmissionTypeID { get; set; }
        public string SubmissionType { get; set; }
        public int StatusID { get; set; }
        public string Status { get; set; }
        public DateTime? StartEffectiveDate { get; set; }
        public DateTime? EndEffectiveDate { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
