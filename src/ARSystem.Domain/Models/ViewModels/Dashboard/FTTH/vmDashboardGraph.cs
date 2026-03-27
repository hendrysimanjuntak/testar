using System.Globalization;

namespace ARSystem.Domain.Models.ViewModels.Dashboard.FTTH
{
    public class vmDashboardGraph
    {
        public int Month { get; set; }
        public long TotalAmount { get; set; }
        public int TotalItem { get; set; }
        public string MonthName => CultureInfo.CurrentCulture.DateTimeFormat
            .GetAbbreviatedMonthName(Month)
            .ToUpper();
        public string Label { get; set; } = null!;
    }
}
