namespace ARSystem.Domain.Models.ViewModels.Dashboard.FTTH
{
    public class vmFTTHDashboardSummaryPercentage
    {
        public int Term { get; set; }
        public string Period { get; set; } = "";
        public int Homepass { get; set; }
        public int Reduce { get; set; }
        public int Installed { get; set; }
        public int TotalHomepass { get; set; }
        public int NewHomeConnected { get; set; }
        public int Dismantle { get; set; }
        public int TotalConnected { get; set; }
        public decimal PercentageConnected { get; set; }
    }
}
