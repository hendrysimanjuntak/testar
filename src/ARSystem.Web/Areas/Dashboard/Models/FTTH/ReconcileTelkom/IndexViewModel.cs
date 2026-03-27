namespace ARSystem.Web.Areas.Dashboard.Models.FTTH.ReconcileTelkom
{
    public class IndexViewModel
    {
        public int StatusID { get; set; }
        public int CompanyId { get; set; }
        public string? CustomerId { get; set; }
        public string? BAPSType { get; set; }
        public string? DeploymentGroupId { get; set; }
        public string? SONumber { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
