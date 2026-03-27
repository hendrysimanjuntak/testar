using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Modules.RestHelper;
using ARSystem.Application.Services.Modules.RestHelper;
using ARSystem.Domain.Models.ViewModels.Dashboard.FTTH;
using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Data;

namespace ARSystem.Web.Areas.Dashboard.Controllers.FTTH
{
    [Area("Dashboard")]
    [SubArea("FTTH")]
    public class BillingController : Controller
    {
        private readonly ApiModulesSettings _settings;
        private readonly IRestHelperService _IRestHelperService;
        public BillingController(IOptions<ApiModulesSettings> options, IRestHelperService IRestHelperService)
        {
            _settings = options.Value;
            _IRestHelperService = IRestHelperService;
        }

        public IActionResult Index()
        {
            return View("~/Areas/Dashboard/Views/FTTH/Billing/Index.cshtml");
        }

        [HttpPost("ExportExcelBilling")]
        public async Task<IActionResult> ExportDetail([FromBody] vmFTTHDashboardBilling vmFTTHDashboardBilling)
        {
            try
            {
                var dt = new DataTable();

                if (vmFTTHDashboardBilling.showAmount == false)
                {
                    var data = await _IRestHelperService.SendPostApiRequestAsync<vmFTTHDashboardSummaryBilling>(
                        _settings.Dashboard, "/FTTH/Billing/SummaryExport", vmFTTHDashboardBilling);

                    var columnMappings = new Dictionary<string, string>
                    {
                        { "Customer", "Customer"},
                        { "HomepassDone", "Homepass Done"},
                        { "HomeconnectedSubmit", "Homeconnected Submitted"},
                        { "HomeconnectedWaiting", "Homeconnected Approved"},
                        { "HomeconnectedReject", "Homeconnected Rejected"},
                        { "Total", "Total"},
                        { "Percentage", "Percentage"},
                    };

                    foreach (var col in columnMappings)
                    {
                        dt.Columns.Add(col.Value);
                    }

                    foreach (var item in data)
                    {
                        var row = dt.NewRow();
                        foreach (var col in columnMappings)
                        {
                            var prop = typeof(vmFTTHDashboardSummaryBilling).GetProperty(col.Key);
                            var value = prop?.GetValue(item);

                            if (value is IEnumerable<int> intList && !(value is string))
                            {
                                row[col.Value] = string.Join(", ", intList);
                            }
                            else
                            {
                                row[col.Value] = value ?? DBNull.Value;
                            }
                        }
                        dt.Rows.Add(row);
                    }
                }
                else
                {
                    var data = await _IRestHelperService.SendPostApiRequestAsync<vmFTTHDashboardSummaryBillingAmount>(
                        _settings.Dashboard, "/FTTH/Billing/SummaryAmountExport", vmFTTHDashboardBilling);

                    var columnMappings = new Dictionary<string, string>
                    {
                        { "Customer", "Customer"},
                        { "HomepassDone", "Homepass Done"},
                        { "HomeconnectedSubmit", "Homeconnected Submitted"},
                        { "HomeconnectedWaiting", "Homeconnected Approved"},
                        { "HomeconnectedReject", "Homeconnected Rejected"},
                        { "Total", "Total"},
                        { "Percentage", "Percentage"},
                    };

                    foreach (var col in columnMappings)
                    {
                        dt.Columns.Add(col.Value);
                    }

                    foreach (var item in data)
                    {
                        var row = dt.NewRow();
                        foreach (var col in columnMappings)
                        {
                            var prop = typeof(vmFTTHDashboardSummaryBillingAmount).GetProperty(col.Key);
                            var value = prop?.GetValue(item);

                            if (value is IEnumerable<int> intList && !(value is string))
                            {
                                row[col.Value] = string.Join(", ", intList);
                            }
                            else
                            {
                                row[col.Value] = value ?? DBNull.Value;
                            }
                        }
                        dt.Rows.Add(row);
                    }
                }

                var fileBytes = GenerateExcelBytes("Billing Daily Monitoring", dt);
                var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                var fileName = "Billing_Daily_Monitoring_Detail.xlsx";
                return File(fileBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
        public static byte[] GenerateExcelBytes(string sheetName, DataTable dt)
        {
            using (var workbook = new XLWorkbook())
            {
                workbook.Worksheets.Add(dt, sheetName);

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
    }
}
