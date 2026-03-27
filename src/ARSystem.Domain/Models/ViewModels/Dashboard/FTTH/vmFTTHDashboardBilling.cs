namespace ARSystem.Domain.Models.ViewModels.Dashboard.FTTH
{
    public class vmFTTHDashboardBilling
    {
        public string? vStartPeriod { get; set; } = null!;
        public string? vEndPeriod { get; set; } = null!;

        //public int vCompany { get; set; }
        public string? vOperator { get; set; } = null!;
        public bool showAmount { get; set; }
    }
}
