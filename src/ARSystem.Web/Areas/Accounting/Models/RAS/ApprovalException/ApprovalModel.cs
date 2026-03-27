using System.ComponentModel.DataAnnotations;

namespace ARSystem.Web.Areas.Accounting.Models.RAS.ApprovalException
{
    public class ApprovalModel
    {
        [Required(ErrorMessage = "Please select decision.")]
        public string Decision { get; set; }

        [Required(ErrorMessage = "Please insert remarks.")]
        public string Remarks { get; set; }
    }
}
