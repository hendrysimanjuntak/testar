using Microsoft.AspNetCore.Http;

namespace ARSystem.Domain.Models.ViewModels.FTTH.OTCHCXL
{
    public class vmFTTHOTCHCXLSubmit
    {
        public HeaderOTC Header { get; set; }
        public List<DetailOTC> Details { get; set; }
    }

    public class HeaderOTC
    {
        public string PONumber { get; set; }
        public DateTime PODate { get; set; }
        public string? CustomerID { get; set; }
        public string? CompanyID { get; set; }
        public DateTime? StartInvoiceDate { get; set; }
        public DateTime? EndInvoiceDate { get; set; }
        public int? TotalHomepass { get; set; }
        public int? TotalConnected { get; set; }
        public int? TotalDismantled { get; set; }
        public decimal? TotalConnectedPrice { get; set; }
        public decimal? TotalDismantledPrice { get; set; }
        public decimal? TotalAmountCurrent { get; set; }
        public string? UploadRemark { get; set; }
        public IFormFile? FileDocumentPO { get; set; }
        public IFormFile? FileDocumentHP { get; set; }
    }

    public class DetailOTC
    {
        public string? SONumber { get; set; }
        public string? WOID { get; set; }
        public int Term { get; set; }
        public string? HomepassID { get; set; }
        public string? ConnectivityStatus { get; set; }
        public string? RegionName { get; set; }
        public string? ProvinceName { get; set; }
        public string? ResidenceName { get; set; }
        public DateTime? ConnectedDate { get; set; }
        public DateTime? DismantledDate { get; set; }
        public decimal? ConnectedPrice { get; set; }
        public decimal? DismantledPrice { get; set; }
    }

}
