namespace ARSystem.Integration.SecureAccess.Models.Account
{
    public class RecaptchaSettings
    {
        public string ActiveVersion { get; set; } = "v3"; // Default ke v3 jika tidak diset
        public RecaptchaV3Settings? V3 { get; set; }
        public RecaptchaV2Settings? V2 { get; set; }

        // Helper untuk mendapatkan SiteKey aktif (opsional tapi berguna)
        public string? GetActiveSiteKey() => ActiveVersion?.ToLowerInvariant() switch
        {
            "v3" => V3?.SiteKey,
            "v2_checkbox" => V2?.SiteKey,
            "v2_invisible" => V2?.SiteKey,
            _ => null
        };

        // Helper untuk mendapatkan SecretKey aktif (opsional tapi berguna)
        public string? GetActiveSecretKey() => ActiveVersion?.ToLowerInvariant() switch
        {
            "v3" => V3?.SecretKey,
            "v2_checkbox" => V2?.SecretKey,
            "v2_invisible" => V2?.SecretKey,
            _ => null
        };
    }

    public class RecaptchaV3Settings
    {
        public string SiteKey { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;
        public double Threshold { get; set; } = 0.5;
    }

    public class RecaptchaV2Settings
    {
        public string SiteKey { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;
    }
}
