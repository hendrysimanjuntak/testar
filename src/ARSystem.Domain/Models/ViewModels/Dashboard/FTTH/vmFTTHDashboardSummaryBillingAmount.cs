namespace ARSystem.Domain.Models.ViewModels.Dashboard.FTTH
{
    public class vmFTTHDashboardSummaryBillingAmount
    {
        public string Customer { get; set; } = "";
        public long HomepassDone { get; set; }
        public long HomeconnectedSubmit { get; set; }
        public long HomeconnectedWaiting { get; set; }
        public long HomeconnectedReject { get; set; }
        public long Total { get; set; }
        public decimal Percentage { get; set; }
    }
}
