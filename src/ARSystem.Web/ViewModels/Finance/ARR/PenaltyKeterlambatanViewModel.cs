using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;

namespace ARSystem.Web.ViewModels.Finance.ARR
{
    public class PenaltyKeterlambatanViewModel
    {
        [Required(ErrorMessage = "CompanyID cannot be empty.")]
        public int? CompanyID { get; set; }

        [Required(ErrorMessage = "Please select a Customer.")]
        public string CustomerID { get; set; } = string.Empty;

        [Required(ErrorMessage = "PenaltyType cannot be empty.")]
        public string PenaltyType { get; set; } = string.Empty;

        [Required(ErrorMessage = "MaxDueDate cannot be empty.")]
        public string MaxDueDate { get; set; } = string.Empty;

        [Required(ErrorMessage = "Numerator cannot be empty.")]
        public string Numerator { get; set; } = string.Empty;

        [Required(ErrorMessage = "Denominator cannot be empty.")]
        public string Denominator { get; set; } = string.Empty;

        [Required(ErrorMessage = "EffectiveDate cannot be empty.")]
        public string EffectiveDate { get; set; } = string.Empty;

        [Required(ErrorMessage = "Start Date cannot be empty.")]
        public string StartDate { get; set; } = string.Empty;

        [Required(ErrorMessage = "End Date cannot be empty.")]
        public string EndDate { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description cannot be empty.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "MaxPenalty cannot be empty.")]
        public string MaxPenalty { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        //HoldUnhold
        [Required(ErrorMessage = "ReqType cannot be empty.")]
        public string ReqType { get; set; } = string.Empty;
        [Required(ErrorMessage = "Reason cannot be empty.")]
        public string Reason { get; set; } = string.Empty;
        [Required(ErrorMessage = "Attachment cannot be empty.")]
        public string Attachment { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please insert File.")]
        public IFormFile UploadInvoiceFile { get; set; }

    }
}
