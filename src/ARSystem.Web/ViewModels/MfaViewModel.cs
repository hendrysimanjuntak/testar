using System.ComponentModel.DataAnnotations;

namespace ARSystem.Web.ViewModels
{
	public class MfaViewModel
	{
		[Required(ErrorMessage = "Kode 2FA wajib diisi.")]
		[Display(Name = "Kode Autentikator")]
		public string TwoFactorCode { get; set; }

		// Properti ini tidak ditampilkan di form tapi dibutuhkan untuk proses POST
		public string? ReturnUrl { get; set; }

        // Properti baru untuk View
        public bool IsMfaEnabledByUser { get; set; } // Status dari WCF GetUserMFA().IsEnabled
        public string? QrCodeBase64 { get; set; }    // Base64 string jika IsMfaEnabledByUser = false
    }
}
