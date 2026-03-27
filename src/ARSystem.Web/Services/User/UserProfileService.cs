using ARSystem.Web.Models.Account;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace ARSystem.Web.Services.User
{
    public class UserProfileService : IUserProfileService
    {
        private readonly HttpClient _httpClient;
        private readonly UserProfileApiSettings _settings;

        public UserProfileService(HttpClient httpClient, IOptions<UserProfileApiSettings> options)
        {
            _httpClient = httpClient;
            _settings = options.Value;
        }

        public async Task<UserProfile> GetUserProfileByUsernameAsync(string username)
        {
            var requestUrl = $"{_settings.BaseUrl}{username}";
            var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            request.Headers.Add("X-ApiKey", _settings.StaticToken);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var jsonString = await response.Content.ReadAsStringAsync();

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            using var jsonDoc = JsonDocument.Parse(jsonString);
            var root = jsonDoc.RootElement;

            // Pastikan data berupa array dan ambil elemen pertama
            var dataElement = root.GetProperty("data");
            if (dataElement.ValueKind == JsonValueKind.Array && dataElement.GetArrayLength() > 0)
            {
                var userJson = dataElement[0].ToString();
                var userProfile = JsonSerializer.Deserialize<UserProfile>(userJson, jsonOptions);
                return userProfile;
            }

            return null;
        }

    }

}
