using SecureAccessServiceReference;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using System.Net.Http;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Integration.SecureAccess.Tools
{
    public class BrowserTools : IBrowserTools
    {
		private readonly IHttpContextAccessor _httpCtx;
		public BrowserTools(IHttpContextAccessor httpCtx)
			=> _httpCtx = httpCtx;

		public string GetClientIp()
		{
			var forwardedHeader = _httpCtx.HttpContext?.Request.Headers["X-Forwarded-For"].FirstOrDefault();
			if (!string.IsNullOrEmpty(forwardedHeader))
			{
				return forwardedHeader;
			}

			return _httpCtx.HttpContext?.Connection.RemoteIpAddress?.ToString();
		}

		public string GetUserAgent()
		{
			return _httpCtx.HttpContext?.Request.Headers["User-Agent"].ToString();
		}
		public string GetBrowser()
		{
			return _httpCtx.HttpContext?.Request.Headers["User-Agent"].ToString();
		}

		public string TBiGUniqueCode()
		{
			var ctx = _httpCtx.HttpContext!;
			var key = "TBiGUniqueCode";
			var code = ctx.Request.Cookies[key];
			if (string.IsNullOrEmpty(code))
			{
				code = Guid.NewGuid().ToString();
				var option = new CookieOptions
				{
					Secure = ctx.Request.IsHttps,
					Expires = DateTime.Now.AddYears(10),
					Path = "/"
				};
				ctx.Response.Cookies.Append(key, code, option);
			}
			return code;
		}

		public HttpClient SetCookieAuth(HttpClient httpClient, string urlTarget)
		{
			var ctx = _httpCtx.HttpContext!;

			var cookieContainer = new CookieContainer();

			string? companyGroupID = ctx.Request.Cookies["CompanyGroupID"];
			string? companyGroupName = ctx.Request.Cookies["CompanyGroupName"];
			string? TBiGUniqueCode = ctx.Request.Cookies["TBiGUniqueCode"];
			string? AuthCookie = ctx.Request.Cookies["ARSystem.AuthCookie"];

			if (!string.IsNullOrEmpty(companyGroupID)) cookieContainer.Add(new Uri(urlTarget), new Cookie("CompanyGroupID", companyGroupID));

			if (!string.IsNullOrEmpty(companyGroupName)) cookieContainer.Add(new Uri(urlTarget), new Cookie("CompanyGroupName", companyGroupName));

			if (!string.IsNullOrEmpty(TBiGUniqueCode)) cookieContainer.Add(new Uri(urlTarget), new Cookie("TBiGUniqueCode", TBiGUniqueCode));
			if (!string.IsNullOrEmpty(AuthCookie)) cookieContainer.Add(new Uri(urlTarget), new Cookie("ARSystem.AuthCookie", AuthCookie));

			var handler = new HttpClientHandler
			{
				CookieContainer = cookieContainer,
				ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
			};

			httpClient = new HttpClient(handler);
			httpClient.DefaultRequestHeaders.Accept.Clear();
			httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

			return httpClient;
		}
	}
}
