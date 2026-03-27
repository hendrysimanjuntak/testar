namespace ARSystem.Web.Areas.Dashboard.Models.FTTH.Homeconnect
{
    public class IndexViewModel
    {
        public int CompanyId { get; set; }
        public int OperatorId { get; set; }
        public string? DeploymentGroupId { get; set; }
        public int RegionId { get; set; }
        public DateTime ConnectedYear { get; set; }
        public int? QuarterId { get; set; }
        public string? Cluster { get; set; }
    }
}
