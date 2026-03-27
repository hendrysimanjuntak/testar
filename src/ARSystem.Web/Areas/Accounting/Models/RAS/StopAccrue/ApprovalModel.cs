using System.ComponentModel.DataAnnotations;

namespace ARSystem.Web.Areas.Accounting.Models.RAS.StopAccrue
{
    public class ApprovalModel
    {
        [Required(ErrorMessage = "Please select status.")]
        public string Decision { get; set; }

        [Required(ErrorMessage = "Please insert remarks.")]
        public string ApprovalRemarks { get; set; }
    }
}
