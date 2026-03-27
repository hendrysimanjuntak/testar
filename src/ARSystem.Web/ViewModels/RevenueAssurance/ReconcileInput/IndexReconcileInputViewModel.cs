using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;

namespace ARSystem.Web.ViewModels.RevenueAssurance.ReconcileInput
{
	public class IndexReconcileInputViewModel
	{
		[Required(ErrorMessage = "Company Invoice cannot be empty.")]
		public string? fsCompany { get; set; }

		[Required(ErrorMessage = "Customer Invoice cannot be empty.")]
		public string fsCustomer { get; set; } = string.Empty;

		[Required(ErrorMessage = "Recurring Year cannot be empty.")]
		public string fsYear { get; set; } = string.Empty;
	}
}
