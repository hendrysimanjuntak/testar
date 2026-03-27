using SecureAccessServiceReference;

namespace ARSystem.Integration.SecureAccess.Services.User
{
	public interface IAccountService
	{
		Task<vmUserLogin> LoginValidationAsync(string userid, string password);
		Task<vmUserLogin> LoginAsync(string userid, string password);

		Task<vmUserCredential?> ValidateTokenAsync(string sessionToken); // Ganti LoginResponseData

		Task LogoutAsync(string userToken);
		Task<bool> IsMfaAppEnabledAsync();

		// Mendapatkan detail konfigurasi MFA user
		Task<mstUserMFA?> GetMfaDetailsAsync(string userId);

		// Mendapatkan QR Code sebagai base64 string
		Task<string?> GetMfaQrCodeAsync(string authenticatorKey, string userId);

		Task<bool> VerifyMfaAsync(string totp, string userId, string authenticatorKey);

        Task<bool> CheckUserTokenAsync(string token);
    }
}
