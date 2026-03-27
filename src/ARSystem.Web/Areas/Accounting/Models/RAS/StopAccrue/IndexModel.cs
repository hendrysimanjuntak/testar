using System.ComponentModel.DataAnnotations;

namespace ARSystem.Web.Areas.Accounting.Models.RAS.StopAccrue
{
    public class IndexModel
    {
        public int StatusID { get; set; }
        public int SubmissionTypeID { get; set; }

        [Required(ErrorMessage = "Please Insert Attachment.")]
        public IFormFile Attachment { get; set; }

        [Required(ErrorMessage = "Please Fill Sign Date.")]
        public DateTime SignDate { get; set; }
    }
}
