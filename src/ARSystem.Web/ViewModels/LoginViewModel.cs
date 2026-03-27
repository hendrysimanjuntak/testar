using System.ComponentModel.DataAnnotations;

namespace ARSystem.Web.ViewModels
{
	public class LoginViewModel
	{
		// Ganti Email dengan UserId
		[Required(ErrorMessage = "User ID wajib diisi.")]
		[Display(Name = "User ID")] // Sesuaikan labelnya
		public string UserId { get; set; } // Nama properti bebas (UserId, Username, Nik, dll.)

		[Required(ErrorMessage = "Password wajib diisi.")]
		[DataType(DataType.Password)]
		public string Password { get; set; }

		// HAPUS: RememberMe
		// public bool RememberMe { get; set; }

		// TAMBAHKAN: Untuk menampung token reCAPTCHA dari form
		[Required(ErrorMessage = "Token reCAPTCHA tidak ditemukan.")] // Validasi dasar
		public string RecaptchaToken { get; set; }
	}
}
