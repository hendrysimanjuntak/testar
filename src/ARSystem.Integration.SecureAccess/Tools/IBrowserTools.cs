using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Integration.SecureAccess.Tools
{
	public interface IBrowserTools
	{
		public string GetClientIp();
		public string GetUserAgent();
		public string GetBrowser();

		string TBiGUniqueCode();

		HttpClient SetCookieAuth(HttpClient httpClient, string urlTarget);
	}
}
