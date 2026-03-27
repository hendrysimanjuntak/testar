using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Domain.Models.ViewModels.StopAccrue
{
    public class vmSONumbException
    {
        public int? ID { get; set; }
        public string? RequestNumber { get; set; }
        public string? Remarks { get; set; }
        public int? StatusID { get; set; }
        public IFormFile? Attachment { get; set; }
        public string Action { get; set; } = "draft";
        public List<trxSONumbExceptionDetail> SONumberList { get; set; }
    }
}
