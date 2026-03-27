namespace ARSystem.Application.DTOs.RAS.StopAccrue
{
    public class DocumentPICDetailDto
    {
        public string? PIC { get; set; }
        public string? PICDivision { get; set; }
        public string? DirectorateCode { get; set; }
        public int? CountSONumberPIC { get; set; }
        public string? Operator { get; set; }
        public string? CategoryCase { get; set; }
        public string? IsInternal { get; set; }
        public string? IsExternal { get; set; }
        public string? RootCause { get; set; }
        public string? DetailCase { get; set; }
        public decimal? SumRevenueAmount { get; set; }
    }
}
