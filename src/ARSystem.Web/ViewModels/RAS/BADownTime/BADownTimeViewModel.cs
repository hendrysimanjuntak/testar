using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;

namespace ARSystem.Web.ViewModels.RAS.BADownTime
{
    public class BADownTimeViewModel
    {
        [Required(ErrorMessage = "CompanyID cannot be empty.")]
        public int? CompanyID { get; set; }

        [Required(ErrorMessage = "Please select a Operator.")]
        public string OperatorID { get; set; } = string.Empty;

        [Required(ErrorMessage = "PenaltyAmount cannot be empty.")]
        public string PenaltyAmount { get; set; } = string.Empty;

        [Required(ErrorMessage = "PenaltyPeriod cannot be empty.")]
        public string PenaltyPeriod { get; set; } = string.Empty;

        [Required(ErrorMessage = "Attachment cannot be empty.")]
        public string Attachment { get; set; } = string.Empty;

        [Required(ErrorMessage = "Remarks cannot be empty.")]
        public string Remarks { get; set; } = string.Empty;

        //[Required(ErrorMessage = "Remarks cannot be empty.")]
        public string RemarksReq { get; set; } = string.Empty;

        [Required(ErrorMessage = "InvNo cannot be empty.")]
        public string InvNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Action cannot be empty.")]
        public string Action { get; set; } = string.Empty;
        [Required(ErrorMessage = "Status cannot be empty.")]
        public string StatusID { get; set; } = string.Empty;



        public bool IsActive { get; set; }
    }
}
