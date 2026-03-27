using System.Data;
using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Application.Interfaces;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace ARSystem.Web.Areas.Accounting.Controllers.RAS
{
    [Area("Accounting")]
    [SubArea("RAS")]
    public class ApprovalExceptionController : Controller
    {
        private readonly ApiModulesSettings _settings;
        public static class ActionTokens
        {
            public const string Index = "cdf9e06c-ec6a-4d15-8c1e-a80b4242b19d";
            public const string SubmitApproval = "6f33a987-6caf-4b1a-8f19-ede83da9cdc7";
        }

        public ApprovalExceptionController(IOptions<ApiModulesSettings> options)
        {
            _settings = options.Value;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Areas/Accounting/Views/RAS/ApprovalException/Index.cshtml");
        }
        public IActionResult SubmitApproval(string ID)
        {
            ViewBag.ID = ID;
            return View("~/Areas/Accounting/Views/RAS/ApprovalException/SubmitApproval.cshtml");
        }
        public async Task<IActionResult> Export(string? StartDate, string? EndDate)
        {
            try
            {
                string endpointUrl = "/ApprovalException/Grid/parameter";
                var queryParams = new List<string>();

                if (!StartDate.IsNullOrEmpty())
                    queryParams.Add("StartDate=" + Uri.EscapeDataString(StartDate));

                if (!EndDate.IsNullOrEmpty())
                    queryParams.Add("EndDate=" + Uri.EscapeDataString(EndDate));

                if (queryParams.Count > 0)
                    endpointUrl += "?" + string.Join("&", queryParams);

                var data = await Common.SendApiRequestAsync<List<vwApprovalException>>(
                    _settings.RAS, endpointUrl, HttpContext
                );

                var columnMappings = new Dictionary<string, string>
                {
                    { "RequestNumber", "Request Number" },
                    { "TotalSONumb", "Total SO Number" },
                    { "Status", "Status" },
                    { "RequestDate", "Request Date" },
                    { "RequestUser", "Request User" },
                };

                var dt = new DataTable();
                foreach (var col in columnMappings)
                    dt.Columns.Add(col.Value, typeof(string));

                foreach (var item in data)
                {
                    var row = dt.NewRow();
                    foreach (var col in columnMappings)
                    {
                        var prop = typeof(vwApprovalException).GetProperty(col.Key);
                        string strValue = prop?.GetValue(item)?.ToString() ?? "";
                        row[col.Value] = strValue;
                    }
                    dt.Rows.Add(row);
                }

                await Common.ExportToExcel("ApprovalException", dt, HttpContext);
                return new EmptyResult();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
    }
}
