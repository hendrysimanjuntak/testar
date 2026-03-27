namespace ARSystem.Web.Areas.Dashboard.Models
{
    public class ChartViewModel
    {
        public List<MonthlyChartViewModel> Data { get; set; }
        public bool ShowAmount { get; set; } = true;
    }
}
