namespace ARSystem.Domain.Models.ViewModels.DataCorrective
{
    public class vmDataCorrective
    {
        public int ID { get; set; }
        public string? soNumber { get; set; }
        public string? remarkAdjustment { get; set; }
        public string? generateType { get; set; }
        public decimal? AmountAdjustment { get; set; }
        public decimal? NormalRevenue { get; set; }
        public decimal? NetRevenue { get; set; }
        public decimal? BalanceAcrue { get; set; }
        public string? ValidationStatus { get; set; }
        public string? AdjusmentOthers { get; set; }
        public string? Message { get; set; }

        public string? Period { get; set; }
    }
}
