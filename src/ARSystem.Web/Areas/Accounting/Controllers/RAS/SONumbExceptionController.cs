using System.Data;
using System.Text;
using ARSystem.Application.Interfaces;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ARSystem.Web.Areas.Accounting.Controllers.RAS
{
    [Area("Accounting")]
    [SubArea("RAS")]
    public class SONumbExceptionController : Controller
    {
        private readonly ApiModulesSettings _settings;
        public static class ActionTokens
        {
            public const string Index = "0c7b9127-55ed-490c-a00f-c10e329e96cb";
            public const string Request = "f1afc874-1919-4a1d-b209-e568d9a7a0a7";
            public const string Detail = "6c4deda2-0e59-4b68-8450-ecede3ff2189";
        }

        public SONumbExceptionController(IOptions<ApiModulesSettings> options)
        {
            _settings = options.Value;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Areas/Accounting/Views/RAS/SONumbException/Index.cshtml");
        }
        public IActionResult Request()
        {
            return View("~/Areas/Accounting/Views/RAS/SONumbException/Request.cshtml");
        }
        public IActionResult Detail(string ID)
        {
            var decodedId = Encoding.UTF8.GetString(Convert.FromBase64String(ID));
            ViewBag.ID = decodedId;
            return View("~/Areas/Accounting/Views/RAS/SONumbException/Detail.cshtml");
        }
        public async Task<IActionResult> ExportRequestData()
        {
            try
            {
                string endpointUrl = "/SONumbException/GridRequest";

                var data = await Common.SendApiRequestAsync<List<vwSONumbException>>(
                    _settings.RAS, endpointUrl, HttpContext
                );

                var columnMappings = new Dictionary<string, string>
                {
                    { "RequestNumber", "Request Number" },
                    { "TotalSONumb", "Total SONumb" },
                    { "Status", "Status" },
                    { "RequestDate", "Request Date" }
                };

                var dt = new DataTable();
                foreach (var col in columnMappings)
                    dt.Columns.Add(col.Value, typeof(string));

                foreach (var item in data)
                {
                    var row = dt.NewRow();
                    foreach (var col in columnMappings)
                    {
                        var prop = typeof(vwSONumbException).GetProperty(col.Key);
                        string strValue = prop?.GetValue(item)?.ToString() ?? "";
                        row[col.Value] = strValue;
                    }
                    dt.Rows.Add(row);
                }

                await Common.ExportToExcel("RequestSONumbException", dt, HttpContext);
                return new EmptyResult();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
        public async Task<IActionResult> DownloadTemplate()
        {
            try
            {
                var dt = new DataTable();

                dt.Columns.Add("SONumber", typeof(string));
                dt.Columns.Add("Dismantle Date", typeof(string));
                dt.Columns.Add("Remarks", typeof(string));

                var instructionRow = dt.NewRow();
                instructionRow["SONumber"] = "TEXT - contoh: 012345";
                instructionRow["Dismantle Date"] = "DATE - format: DD/MM/YYYY";
                instructionRow["Remarks"] = "TEXT - catatan bebas";
                dt.Rows.Add(instructionRow);

                var sampleRow = dt.NewRow();
                sampleRow["SONumber"] = "'012345";
                sampleRow["Dismantle Date"] = DateTime.Now.ToString("dd/MM/yyyy");
                sampleRow["Remarks"] = "Sample remarks text";
                dt.Rows.Add(sampleRow);

                for (int i = 0; i < 3; i++)
                {
                    dt.Rows.Add(dt.NewRow());
                }
                await Common.ExportToExcel("Template Upload SONumb", dt, HttpContext);
                return new EmptyResult();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });

            }
        }
    }
}
