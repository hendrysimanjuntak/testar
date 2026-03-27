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
    public class HomeconnectController : Controller
    {
        private readonly ApiModulesSettings _settings;
        private readonly IRestHelperService _IRestHelperService;
        public HomeconnectController(IOptions<ApiModulesSettings> options, IRestHelperService IRestHelperService) 
        {
            _settings = options.Value;
            _IRestHelperService = IRestHelperService;
        }

        public IActionResult Index()
        {
            return View("~/Areas/Dashboard/Views/FTTH/Homeconnect/Index.cshtml");
        }

        [HttpPost("ExportExcelHomeconnect")]
        public async Task<IActionResult> Export([FromBody] vmFTTHDashboard vmFTTHDashboard)
        {
            try
            {
                var data = await _IRestHelperService.SendPostApiRequestAsync<vmFTTHDashboardStatistic>(
                    _settings.Dashboard, "/FTTH/Homeconnect/SummaryExport", vmFTTHDashboard);

                var columnMappings = new Dictionary<string, string>
                {
                    { "GroupDeploymentNumber", "Deployment Group"},
                    { "HCInstallation", "Installed"},
                    { "HCUninstallation", "Uninstalled"},
                    { "Connected", "Home Connected"},
                };

                var dt = new System.Data.DataTable();
                foreach (var col in columnMappings)
                {
                    dt.Columns.Add(col.Value);
                }

                foreach (var item in data)
                {
                    var row = dt.NewRow();
                    foreach (var col in columnMappings)
                    {
                        var prop = typeof(vmFTTHDashboardStatistic).GetProperty(col.Key);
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


                var fileBytes = GenerateExcelBytes("Homeconnect Daily Monitoring", dt);
                var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                var fileName = "Homeconnect_Daily_Monitoring.xlsx";
                return File(fileBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }

        [HttpPost("ExportExcelDetailHomeconnect")]
        public async Task<IActionResult> ExportDetail([FromBody] vmFTTHDashboard vmFTTHDashboard)
        {
            try
            {
                var data = await _IRestHelperService.SendPostApiRequestAsync<vmFTTHDashboardSummaryPercentage>(
                    _settings.Dashboard, "/FTTH/Homeconnect/SummaryDetailExport", vmFTTHDashboard);

                var columnMappings = new Dictionary<string, string>
                    {
                        { "Term", "Total"},
                        { "Period", "Period Actual"},
                        { "Homepass", "Current Homepass"},
                        { "Reduce", "Reduce"},
                        { "Installed", "Add"},
                        { "TotalHomepass", "Total Homepass"},
                        { "NewHomeConnected", "New Home Connected"},
                        { "Dismantle", "Dismantle"},
                        { "TotalConnected", "Total Home Connected"},
                        { "PercentageConnected", "Percentage"}
                    };

                var dt = new System.Data.DataTable();
                foreach (var col in columnMappings)
                {
                    dt.Columns.Add(col.Value);
                }

                foreach (var item in data)
                {
                    var row = dt.NewRow();
                    foreach (var col in columnMappings)
                    {
                        var prop = typeof(vmFTTHDashboardSummaryPercentage).GetProperty(col.Key);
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


                var fileBytes = GenerateExcelBytes("Homeconnect Daily Monitoring", dt);
                var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                var fileName = "Homeconnect_Daily_Monitoring.xlsx";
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
