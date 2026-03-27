namespace ARSystem.Web.Areas.Dashboard.Models.Recurring.BillingMonitoring
{
    public class DetailModel
    {
        public int CompanyId { get; set; }
        public int OperatorId { get; set; }
        public string? DeploymentGroupId { get; set; }
        public int RegionId { get; set; }
        public DateTime ConnectedYear { get; set; }
        public int? QuarterId { get; set; }
        public string? Cluster { get; set; }
        public int? BAPSTypeID { get; set; }
    }
}
