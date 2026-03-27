using Microsoft.AspNetCore.Identity;
using SecureAccessServiceReference;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using Newtonsoft.Json.Linq;
using System.Data;
using Azure;
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json;
using OfficeOpenXml;

namespace ARSystem.Web.Helper
{
	public static class Common
	{
		public static string GetClientIp(HttpContext context)
		{
			var forwardedHeader = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
			if (!string.IsNullOrEmpty(forwardedHeader))
			{
				return forwardedHeader;
			}

			return context.Connection.RemoteIpAddress?.ToString();
		}

		public static string GetUserAgent(HttpContext context)
		{
			return context.Request.Headers["User-Agent"].ToString();
		}
		public static string GetBrowser(HttpContext context)
		{
			return context.Request.Headers["User-Agent"].ToString();
		}

		public static string GetFileTimeStamp(string fileName)
		{
			string fileExtension = fileName.Substring(fileName.LastIndexOf("."));
			return DateTime.Now.ToString("yyyyMMddhhmmss") + fileExtension;
		}

		public static string ConvertDateTimeToIndDate(DateTime Date)
		{
			if (Date == null) return "";
			var month = "";
			switch (Date.Month)
			{
				case 1:
					month = "Januari";
					break;
				case 2:
					month = "Februari";
					break;
				case 3:
					month = "Maret";
					break;
				case 4:
					month = "April";
					break;
				case 5:
					month = "Mei";
					break;
				case 6:
					month = "Juni";
					break;
				case 7:
					month = "Juli";
					break;
				case 8:
					month = "Agustus";
					break;
				case 9:
					month = "September";
					break;
				case 10:
					month = "Oktober";
					break;
				case 11:
					month = "November";
					break;
				case 12:
					month = "Desember";
					break;
			}
			return ((Date.Day < 10) ? "0" + Date.Day : Date.Day.ToString()) + "-" + month + "-" + Date.Year;
		}

		public static string ConvertDateTimeToSQLFormat(string Date)
		{
			string[] Datetemp;
			Datetemp = Date.Split('/');
			string Month = Datetemp[1][0].ToString() == "0" ? Datetemp[1][1].ToString() : Datetemp[1];
			return Month + "/" + Datetemp[0] + "/" + Datetemp[2];
		}
		public static string EncodeBTOA(string toEncode)
		{
			byte[] bytes = Encoding.GetEncoding(28591).GetBytes(toEncode);
			string toReturn = Convert.ToBase64String(bytes);
			return toReturn;
		}

		public static string DecodeBTOA(string toDecode)
		{
			int mod4 = toDecode.Length % 4;
			if (mod4 > 0)
			{
				toDecode += new string('=', 4 - mod4);
			}
			string toReturn = Encoding.UTF8.GetString(Convert.FromBase64String(toDecode));
			return toReturn;
		}

		public static string TBiGUniqueCode(HttpContext context)
		{
			string TBiGUniqueCode = context.Request.Cookies["TBiGUniqueCode"];
            if (context.Request.Cookies["TBiGUniqueCode"] == null)
            {
				TBiGUniqueCode = Guid.NewGuid().ToString();

                CookieOptions option = new CookieOptions();
                option.Secure = context.Request.IsHttps;
                option.Expires = DateTime.Now.AddYears(10);
                option.Path = "/";
                context.Response.Cookies.Append("TBiGUniqueCode", TBiGUniqueCode, option);
            }

			return TBiGUniqueCode;
        }
        public static async Task<T?> SendApiRequestAsync<T>( string baseApiUrl, string endpointPath, HttpContext httpContext)
        {
            var client = AssignClient(baseApiUrl, httpContext);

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

        public static async Task<List<T>?> SendPostApiRequestAsync<T>(
    string baseApiUrl,
    string endpointPath,
    object requestBody,
    HttpContext httpContext)
        {
            var client = AssignClient(baseApiUrl, httpContext);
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

        private static string CombineUrl(string baseApiUrl, string endpointPath)
        {
            return $"{baseApiUrl.TrimEnd('/')}/{endpointPath.TrimStart('/')}";
        }

        public static HttpClient AssignClient(string apiBaseUrl, HttpContext httpContext)
        {
            var apiUri = new Uri(apiBaseUrl);
            var cookieContainer = new CookieContainer();

            string? companyGroupID = httpContext.Request.Cookies["CompanyGroupID"];
            string? companyGroupName = httpContext.Request.Cookies["CompanyGroupName"];
            string? TBiGUniqueCode = httpContext.Request.Cookies["TBiGUniqueCode"];
            string? AuthCookie = httpContext.Request.Cookies["ARSystem.AuthCookie"];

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
        public static async Task ExportToExcel(string strTitle, DataTable dt, HttpContext httpContext)
        {
            try
            {
                ClosedXML.Excel.XLWorkbook wbook = new ClosedXML.Excel.XLWorkbook();
				var worksheet = wbook.Worksheets.Add(dt, strTitle);
				worksheet.Columns().AdjustToContents();

				HttpResponse response = httpContext.Response;
                response.Clear();
                response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                response.Headers.Add("Content-Disposition", $"attachment;filename={strTitle}.xlsx");

                using var memoryStream = new MemoryStream();
                wbook.SaveAs(memoryStream);
                memoryStream.Position = 0;

                await memoryStream.CopyToAsync(response.Body);
                await response.Body.FlushAsync();
            }
            catch (Exception ex)
            {
				throw;
            }
        }

        public static byte[] ExportToExcelMultiSheet(DataSet ds)
        {
            // SET LICENSE (WAJIB UNTUK EPPLUS 6+)
            ExcelPackage.License.SetNonCommercialOrganization("ARSystem");

            using var package = new ExcelPackage();

            foreach (DataTable table in ds.Tables)
            {
                var ws = package.Workbook.Worksheets.Add(table.TableName);

                // INGAT JUMLAH KOLOM
                int totalColumns = table.Columns.Count;
                int totalRows = table.Rows.Count;

                // LOAD DATA
                ws.Cells["A1"].LoadFromDataTable(table, true);

                // ✅ FORMAT KOLOM BERDASARKAN TIPE DATA
                for (int col = 1; col <= totalColumns; col++)
                {
                    var column = table.Columns[col - 1];

                    if (column.DataType == typeof(DateTime))
                    {
                        ws.Column(col).Style.Numberformat.Format = "dd-mmm-yyyy";
                    }
                    else if (column.DataType == typeof(decimal))
                    {
                        ws.Column(col).Style.Numberformat.Format = "#,##0";
                    }
                    else if (column.DataType == typeof(double) || column.DataType == typeof(float))
                    {
                        ws.Column(col).Style.Numberformat.Format = "#,##0.00";
                    }
                }

                // AUTO FIT
                if (ws.Dimension != null)
                    ws.Cells[ws.Dimension.Address].AutoFitColumns();
            }

            return package.GetAsByteArray();
        }
    }
}
