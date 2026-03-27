namespace ARSystem.Domain.Models.ViewModels.Dashboard.FTTH
{
    public class vmFTTHDashboard
    {
        public int? vConnectedYear { get; set; }

        //public int vCompany { get; set; }
        public string? vOperator { get; set; } = null!;
        public int? vQuarter { get; set; }
        public int? vDeploymentGroup { get; set; }
        public string? vCluster { get; set; } = null!;
        public int? vRegion { get; set; }
        public bool showAmount { get; set; }
    }
}
