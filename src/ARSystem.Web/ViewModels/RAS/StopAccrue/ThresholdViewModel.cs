using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ARSystem.Web.ViewModels.RAS.StopAccrue
{
    public class ThresholdViewModel
    {
        public int? ID { get; set; }
        [Required(ErrorMessage = "Amount cannot be empty.")]
        public string? Amount { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a Directorate.")]
        public string? Directorate { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        [Required(ErrorMessage = "Plesae select Period Year.")]
        public int? PeriodYear { get; set; }
    }
}
