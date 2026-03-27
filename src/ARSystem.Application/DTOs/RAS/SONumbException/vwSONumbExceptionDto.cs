namespace ARSystem.Application.DTOs.RAS.SONumbException
{
    public class vwSONumbExceptionDto
    {
        public int ID { get; set; }
        public string? RequestNumber { get; set; }
        public int TotalSONumb { get; set; }
        public string? Status { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
