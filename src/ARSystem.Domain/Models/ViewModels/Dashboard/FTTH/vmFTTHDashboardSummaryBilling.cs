namespace ARSystem.Domain.Models.ViewModels.Dashboard.FTTH
{
    public class vmFTTHDashboardSummaryBilling
    {
        public string Customer { get; set; } = "";
        public int HomepassDone { get; set; }
        public int HomeconnectedSubmit { get; set; }
        public int HomeconnectedWaiting { get; set; }
        public int HomeconnectedReject { get; set; }
        public int Total { get; set; }
        public decimal Percentage { get; set; }
    }
}
