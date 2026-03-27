using ARSystem.Web.ViewModels.CustomValidationAttibute;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Web.ViewModels.RAS.StopAccrue
{
    public class StopAccrueRequestViewModel
    {
        [Required(ErrorMessage = "Please select Submission Type.")]
        public int SubmissionTypeID { get; set; }

        [Required(ErrorMessage = "Please Insert Remarks.")]
        public string? RequestRemarks { get; set; }

        [Required(ErrorMessage = "Please select Effective Date.")]
        public DateTime EffectiveDate { get; set; }

        [Required(ErrorMessage = "Please select Dismantle Date.")]
        public DateTime DismantelDate { get; set; }

        [Required(ErrorMessage = "Please select Category Case.")]
        public int CategoryCase { get; set; }

        [Required(ErrorMessage = "Please select Detail Case.")]
        public int DetailCase { get; set; }

        [Required(ErrorMessage = "Please insert Attachment.")]
        [AllowedExtensions(new string[] { ".pdf", ".xlsx" })]
        [MaxFileSize(2 * 1024 * 1024)]
        public IFormFile Attachment { get; set; }

        [Required(ErrorMessage = "Please insert Attachment.")]
        [AllowedExtensions(new string[] { ".pdf", ".xlsx" })]
        [MaxFileSize(2 * 1024 * 1024)]
        public IFormFile UploadSONumberFile { get; set; }
    }
}
