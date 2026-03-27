using System.Text.Json.Serialization;

namespace ARSystem.Integration.SecureAccess.Models.Account
{
    public class RecaptchaResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        // Nullable karena hanya ada di v3
        [JsonPropertyName("score")]
        public double? Score { get; set; }

        // Nullable karena hanya ada di v3
        [JsonPropertyName("action")]
        public string? Action { get; set; }

        [JsonPropertyName("challenge_ts")]
        public DateTime ChallengeTimestamp { get; set; }

        [JsonPropertyName("hostname")]
        public string? Hostname { get; set; }

        [JsonPropertyName("error-codes")]
        public List<string>? ErrorCodes { get; set; }
    }
}
