using Microsoft.AspNetCore.Http;

namespace ARSystem.Domain.Models.ViewModels.FTTH.OTCHCXL
{
    public class vmFTTHOTCHCXLSaveDetail
    {
        public long HeaderID { get; set; }
        public decimal? ConnectedPrice { get; set; }
        public decimal? DismantledPrice { get; set; }
        public IFormFile? FileDocumentPO { get; set; }
        public List<vmFTTHOTCHCXLSaveDetailItem>? Details { get; set; }
    }

    public class vmFTTHOTCHCXLSaveDetailItem
    {
        public long ID { get; set; }
        public decimal? ConnectedPrice { get; set; }
        public decimal? DismantledPrice { get; set; }
        public IFormFile? FileDocumentPO { get; set; }
    }
}