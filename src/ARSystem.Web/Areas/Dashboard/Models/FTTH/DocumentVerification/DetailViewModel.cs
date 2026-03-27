namespace ARSystem.Web.Areas.Dashboard.Models.FTTH.DocumentVerification
{
    public class DetailViewModel
    {
        public int? CustomerId { get; set; }
        public string? ApprovalStatus { get; set; }
        public string? SoNumber { get; set; }
        public string? InstallationStatus { get; set; }
        public string? TbigWoId { get; set; }
        public DateTime InstallationDate { get; set; }
        public string? CustomerWoId { get; set; }
        public DateTime StartLeaseDate { get; set; }
        public DateTime EndLeaseDate { get; set; }
        public string? HomepassId { get; set; }
        public string? DeploymentBatch { get; set; }
    }
}
