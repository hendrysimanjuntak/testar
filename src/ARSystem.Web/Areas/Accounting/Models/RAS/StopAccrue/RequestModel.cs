using ARSystem.Web.ViewModels.CustomValidationAttibute;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Web.Areas.Accounting.Models.RAS.StopAccrue
{
    public class RequestModel
    {
        [Required(ErrorMessage = "Please select Submission Type.")]
        public int SubmissionTypeID { get; set; }

        [Required(ErrorMessage = "Please select SOW Tenant Type.")]
        public string TenantTypeCategory { get; set; }
        public string? RequestRemarks { get; set; }
        public DateTime? StartEffectiveDate { get; set; }
        public DateTime? EndEffectiveDate { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? AdjustStartDate { get; set; }
        public DateTime? AdjustEndDate { get; set; }
        public DateTime DismantelDate { get; set; }

        [Required(ErrorMessage = "Please insert remarks.")]
        public string CriteriaRemarks { get; set; }

        [Required(ErrorMessage = "Please insert risk mitigation.")]
        public string RiskMitigation { get; set; }

        [Required(ErrorMessage = "Please insert activity plan.")]
        public string ActivityPlan { get; set; }

        [Required(ErrorMessage = "Please select Category Case.")]
        public int CategoryCase { get; set; }

        [Required(ErrorMessage = "Please select Detail Case.")]
        public int DetailCase { get; set; }

        [Required(ErrorMessage = "Please insert Attachment.")]
        //[AllowedExtensions(new string[] { ".pdf", ".xlsx" })]
        //[MaxFileSize(2 * 1024 * 1024)]
        public IFormFile Attachment { get; set; }

        [Required(ErrorMessage = "Please insert File.")]
        //[AllowedExtensions(new string[] { ".pdf", ".xlsx" })]
        //[MaxFileSize(2 * 1024 * 1024)]
        public IFormFile UploadSONumberFile { get; set; }
    }

}
