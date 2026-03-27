namespace ARSystem.Application.DTOs.RAS.StopAccrue
{
    public class DocumentPICDto
    {
        public List<DocumentPICDetailDto>? PICDetail { get; set; }
        public decimal? TotalSumRevenueAmount { get; set; }
        public decimal? TotalCountSONumberPIC { get; set; }
        public decimal? SumAccrueRequested { get; set; }
        public decimal? PercentageAccrueRequested { get; set; }
    }
}
