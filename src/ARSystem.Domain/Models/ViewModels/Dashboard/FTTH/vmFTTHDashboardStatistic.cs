namespace ARSystem.Domain.Models.ViewModels.Dashboard.FTTH
{
    public class vmFTTHDashboardStatistic
    {
        public List<int>? GroupDeploymentNumber { get; set; }
        public int RFSHomepass { get; set; }
        public int RFSHomepassRevoke { get; set; }
        public int HCInstallation { get; set; }
        public int HCUninstallation { get; set; }
        public int Percentage { get; set; }
        public int Connected { get; set; }
        public decimal MRC { get; set; }
        public decimal OTC { get; set; }
    }
}
