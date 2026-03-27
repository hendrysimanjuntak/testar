using SecureAccessServiceReference;

namespace ARSystem.Web.Services.User
{
    public interface IAccountService
    {
        Task<vmUserLogin> LoginValidationAsync(string userid, string password, HttpContext context);
        Task<vmUserLogin> LoginAsync(string userid, string password, HttpContext context);

        Task<vmUserCredential?> ValidateTokenAsync(string sessionToken); // Ganti LoginResponseData

        Task LogoutAsync(string userToken);
        Task<bool> IsMfaAppEnabledAsync();

        // Mendapatkan detail konfigurasi MFA user
        Task<mstUserMFA?> GetMfaDetailsAsync(string userId);

        // Mendapatkan QR Code sebagai base64 string
        Task<string?> GetMfaQrCodeAsync(string authenticatorKey, string userId);

        Task<bool> VerifyMfaAsync(string totp, string userId, string authenticatorKey);
    }
}
