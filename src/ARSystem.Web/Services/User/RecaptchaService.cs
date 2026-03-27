using ARSystem.Web.Models.Account;
using Microsoft.Extensions.Options;

namespace ARSystem.Web.Services.User
{
    public class RecaptchaService : IRecaptchaService
    {
        private readonly HttpClient _httpClient;
        private readonly RecaptchaSettings _settings;
        private readonly ILogger<RecaptchaService> _logger;
        private const string RecaptchaVerifyUrl = "https://www.google.com/recaptcha/api/siteverify";

        public RecaptchaService(
            HttpClient httpClient,
            IOptions<RecaptchaSettings> settings, // Inject IOptions
            ILogger<RecaptchaService> logger)
        {
            _httpClient = httpClient;
            _settings = settings.Value; // Ambil objek settings
            _logger = logger;

            // Validasi awal konfigurasi
            if (string.IsNullOrEmpty(_settings.GetActiveSiteKey()) || string.IsNullOrEmpty(_settings.GetActiveSecretKey()))
            {
                _logger.LogError("reCAPTCHA configuration incomplete for ActiveVersion '{ActiveVersion}'. Check SiteKey and SecretKey in appsettings.json.", _settings.ActiveVersion);
                // Bisa throw exception di sini jika ingin menggagalkan startup
            }
        }

        // Signature tetap sama, expectedAction hanya relevan untuk v3
        public async Task<bool> VerifyAsync(string token, string expectedAction)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                _logger.LogWarning("reCAPTCHA verification attempted with an empty token.");
                return false;
            }

            var secretKey = _settings.GetActiveSecretKey();
            if (string.IsNullOrWhiteSpace(secretKey))
            {
                _logger.LogError("reCAPTCHA SecretKey is missing for ActiveVersion '{ActiveVersion}'. Cannot verify token.", _settings.ActiveVersion);
                return false;
            }

            try
            {
                var content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    {"secret", secretKey},
                    {"response", token}
                    // 'remoteip' opsional
                });

                var response = await _httpClient.PostAsync(RecaptchaVerifyUrl, content);
                response.EnsureSuccessStatusCode();

                var recaptchaResponse = await response.Content.ReadFromJsonAsync<RecaptchaResponse>();

                if (recaptchaResponse == null)
                {
                    _logger.LogError("Failed to deserialize reCAPTCHA verification response from Google.");
                    return false;
                }

                // --- Logika Verifikasi Berdasarkan Versi Aktif ---
                bool isValid = false;
                string activeVersionLower = _settings.ActiveVersion?.ToLowerInvariant() ?? string.Empty;

                if (activeVersionLower == "v3")
                {
                    isValid = recaptchaResponse.Success &&
                              recaptchaResponse.Score.HasValue && // Pastikan score ada
                              recaptchaResponse.Score.Value >= (_settings.V3?.Threshold ?? 0.5) && // Gunakan threshold V3
                              recaptchaResponse.Action == expectedAction; // Cocokkan action

                    if (!isValid)
                    {
                        _logger.LogWarning($"reCAPTCHA v3 verification failed. Success: {recaptchaResponse.Success}, Score: {recaptchaResponse.Score?.ToString() ?? "N/A"}, Threshold: {_settings.V3?.Threshold ?? 0.5}, ActionExpected: {expectedAction}, ActionReceived: {recaptchaResponse.Action ?? "N/A"}, Errors: {string.Join(",", recaptchaResponse.ErrorCodes ?? new List<string>())}");
                    }
                    else
                    {
                        _logger.LogInformation($"reCAPTCHA v3 verification succeeded. Score: {recaptchaResponse.Score}, Action: {recaptchaResponse.Action}");
                    }
                }
                else if (activeVersionLower == "v2_checkbox" || activeVersionLower == "v2_invisible")
                {
                    isValid = recaptchaResponse.Success; // Untuk v2, cukup cek success

                    if (!isValid)
                    {
                        _logger.LogWarning($"reCAPTCHA v2 verification failed. Success: {recaptchaResponse.Success}, Errors: {string.Join(",", recaptchaResponse.ErrorCodes ?? new List<string>())}");
                    }
                    else
                    {
                        _logger.LogInformation($"reCAPTCHA v2 verification succeeded.");
                    }
                }
                else
                {
                    _logger.LogError("Invalid ActiveVersion ('{ActiveVersion}') specified in reCAPTCHA configuration.", _settings.ActiveVersion);
                    isValid = false; // Anggap tidak valid jika versi tidak dikenali
                }

                return isValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during reCAPTCHA verification.");
                return false;
            }
        }
    }
}
