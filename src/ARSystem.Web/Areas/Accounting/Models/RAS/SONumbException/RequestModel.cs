using System.ComponentModel.DataAnnotations;
using ARSystem.Web.ViewModels.CustomValidationAttibute;

namespace ARSystem.Web.Areas.Accounting.Models.RAS.SONumbException
{
    public class RequestModel
    {
        [Required(ErrorMessage = "Please select Company.")]
        public int CompanyID { get; set; }

        [Required(ErrorMessage = "Please select Operator.")]
        public string OperatorID { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select SOW Tenant Type.")]
        public string TenantTypeCategory { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please insert File.")]
        public IFormFile UploadSONumberFile { get; set; }

        [Required(ErrorMessage = "Please insert Attachment.")]
        [AllowedExtensions(new string[] { ".pdf" })]
        [MaxFileSize(2 * 1024 * 1024)]
        public IFormFile Attachment { get; set; }
        public string? Remarks { get; set; }
    }
}
