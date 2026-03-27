using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using ARSystem.Application.Interfaces.Modules.RestHelper;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Application.Services.Modules.RestHelper
{
    public class RestHelperService : IRestHelperService
    {
        private readonly IHttpContextAccessor _IHttpContextAccessor;

        public RestHelperService(IHttpContextAccessor IHttpContextAccessor)
        {
            _IHttpContextAccessor = IHttpContextAccessor;
        }

        public async Task<T?> SendApiRequestAsync<T>(string baseApiUrl, string endpointPath)
        {
            var client = AssignClient(baseApiUrl);

            string fullUrl = CombineUrl(baseApiUrl, endpointPath);

            HttpResponseMessage response;
            try
            {
                response = await client.GetAsync(fullUrl);
            }
            catch (Exception ex)
            {
                throw new HttpRequestException("An error occurred while making the API request.", ex);
            }

            string content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"Failed to retrieve data from API. Response: {content}");
            }

            JObject root = JObject.Parse(content);
            JToken? data = root["data"];
            if (data == null)
            {
                throw new InvalidOperationException("The API response does not contain a 'data' property.");
            }

            return data.ToObject<T>();
        }

        public async Task<List<T>?> SendPostApiRequestAsync<T>(string baseApiUrl, string endpointPath, object requestBody)
        {
            var client = AssignClient(baseApiUrl);
            string fullUrl = CombineUrl(baseApiUrl, endpointPath);

            var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

            HttpResponseMessage response;
            try
            {
                response = await client.PostAsync(fullUrl, content);
            }
            catch (Exception ex)
            {
                throw new HttpRequestException("An error occurred while making the POST API request.", ex);
            }

            string responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException($"Failed to retrieve data from API. Response: {responseContent}");

            var root = JsonConvert.DeserializeObject<ApiResponseRoot<T>>(responseContent);

            if (root == null || root.data == null || root.data.data == null)
                throw new InvalidOperationException("Invalid API response format.");

            return root.data.data.data;
        }

        public class ApiResponseWrapper<T>
        {
            public ApiData<T> data { get; set; }
        }

        public class ApiData<T>
        {
            public int draw { get; set; }
            public int recordsTotal { get; set; }
            public int recordsFiltered { get; set; }
            public List<T> data { get; set; }
        }
        public class ApiResponseRoot<T>
        {
            public int statusCode { get; set; }
            public string message { get; set; }
            public ApiResponseWrapper<T> data { get; set; }
        }

        private  string CombineUrl(string baseApiUrl, string endpointPath)
        {
            return $"{baseApiUrl.TrimEnd('/')}/{endpointPath.TrimStart('/')}";
        }

        public HttpClient AssignClient(string apiBaseUrl)
        {
            var apiUri = new Uri(apiBaseUrl);
            var cookieContainer = new CookieContainer();

            string? companyGroupID = _IHttpContextAccessor.HttpContext.Request.Cookies["CompanyGroupID"];
            string? companyGroupName = _IHttpContextAccessor.HttpContext.Request.Cookies["CompanyGroupName"];
            string? TBiGUniqueCode = _IHttpContextAccessor.HttpContext.Request.Cookies["TBiGUniqueCode"];
            string? AuthCookie = _IHttpContextAccessor.HttpContext.Request.Cookies["ARSystem.AuthCookie"];

            if (!string.IsNullOrEmpty(companyGroupID)) cookieContainer.Add(apiUri, new Cookie("CompanyGroupID", companyGroupID));

            if (!string.IsNullOrEmpty(companyGroupName)) cookieContainer.Add(apiUri, new Cookie("CompanyGroupName", companyGroupName));

            if (!string.IsNullOrEmpty(TBiGUniqueCode)) cookieContainer.Add(apiUri, new Cookie("TBiGUniqueCode", TBiGUniqueCode));
            if (!string.IsNullOrEmpty(AuthCookie)) cookieContainer.Add(apiUri, new Cookie("ARSystem.AuthCookie", AuthCookie));

            var handler = new HttpClientHandler
            {
                CookieContainer = cookieContainer,
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };

            var client = new HttpClient(handler);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            return client;
        }
    }
}
