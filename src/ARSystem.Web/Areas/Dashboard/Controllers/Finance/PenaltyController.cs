using ARSystem.Application.Helpers;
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

namespace ARSystem.Web.Areas.Dashboard.Controllers.Finance
{
    [Area("Dashboard")]
    [SubArea("Finance")]
    public class PenaltyController : Controller
    {
        private readonly ApiModulesSettings _settings;
        private readonly IRestHelperService _IRestHelperService;

        public static class ActionTokens
        {
            //public const string Index = "35add090-688e-4f6b-a0ec-27690b9db560";
            public const string Index = "c401bd72-bf4a-46db-b083-ba9e3387882d";
        }

        public PenaltyController(IOptions<ApiModulesSettings> options, IRestHelperService IRestHelperService, IConfiguration config)
        {
            _settings = options.Value;
            _IRestHelperService = IRestHelperService;
        }

        public IActionResult Index()
        {
            return View("~/Areas/Dashboard/Views/Finance/Penalty/Index.cshtml");
        }

        //[HttpPost("ExportExcelHomepass")]
        //public async Task<IActionResult> Export([FromBody] vmFTTHDashboard vmFTTHDashboard)
        //{
        //    try
        //    {
        //        var data = await _IRestHelperService.SendPostApiRequestAsync<vmFTTHDashboardStatistic>(
        //            _settings.Dashboard, "/FTTH/Homepass/SummaryExport", vmFTTHDashboard);

        //        var columnMappings = new Dictionary<string, string>
        //        {
        //            { "GroupDeploymentNumber", "Deployment Group"},
        //            { "RFSHomepass", "Homepass"},
        //            { "RFSHomepassRevoke", "Revoke"},
        //            { "HCInstallation", "Homeconnect"},
        //            { "Percentage", "Percentage" },
        //        };

        //        var dt = new DataTable();
        //        foreach (var col in columnMappings)
        //        {
        //            dt.Columns.Add(col.Value);
        //        }

        //        foreach (var item in data)
        //        {
        //            var row = dt.NewRow();
        //            foreach (var col in columnMappings)
        //            {
        //                var prop = typeof(vmFTTHDashboardStatistic).GetProperty(col.Key);
        //                var value = prop?.GetValue(item);

        //                if (value is IEnumerable<int> intList && !(value is string))
        //                {
        //                    row[col.Value] = string.Join(", ", intList);
        //                }
        //                else
        //                {
        //                    row[col.Value] = value ?? DBNull.Value;
        //                }
        //            }
        //            dt.Rows.Add(row);
        //        }


        //        var fileBytes = GenerateExcelBytes("Homepass Daily Monitoring", dt);
        //        var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //        var fileName = "Homepass_Daily_Monitoring.xlsx";
        //        return File(fileBytes, contentType, fileName);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
        //    }
        //}


        //[HttpPost("ExportExcelDetailHomepass")]
        //public async Task<IActionResult> ExportDetail([FromBody] vmFTTHDashboard vmFTTHDashboard)
        //{
        //    try
        //    {
        //        var dt = new DataTable();

        //        if (vmFTTHDashboard.showAmount == false)
        //        {
        //            var data = await _IRestHelperService.SendPostApiRequestAsync<vmFTTHDashboardSummaryDetail>(
        //                _settings.Dashboard, "/FTTH/Homepass/SummaryDetailExport", vmFTTHDashboard);

        //            var columnMappings = new Dictionary<string, string>
        //            {
        //                { "Total", "Total Homepass"},
        //                { "Jan", "January"},
        //                { "Feb", "February"},
        //                { "Mar", "March"},
        //                { "Apr", "April"},
        //                { "May", "May"},
        //                { "Jun", "June"},
        //                { "Jul", "July"},
        //                { "Aug", "August"},
        //                { "Sep", "September"},
        //                { "Oct", "October"},
        //                { "Nov", "November"},
        //                { "Dec", "December"},
        //            };

        //            foreach (var col in columnMappings)
        //            {
        //                dt.Columns.Add(col.Value);
        //            }

        //            foreach (var item in data)
        //            {
        //                var row = dt.NewRow();
        //                foreach (var col in columnMappings)
        //                {
        //                    var prop = typeof(vmFTTHDashboardSummaryDetail).GetProperty(col.Key);
        //                    var value = prop?.GetValue(item);

        //                    if (value is IEnumerable<int> intList && !(value is string))
        //                    {
        //                        row[col.Value] = string.Join(", ", intList);
        //                    }
        //                    else
        //                    {
        //                        row[col.Value] = value ?? DBNull.Value;
        //                    }
        //                }
        //                dt.Rows.Add(row);
        //            }
        //        }
        //        else
        //        {
        //            var data = await _IRestHelperService.SendPostApiRequestAsync<vmFTTHDashboardSummaryDetailAmount>(
        //                _settings.Dashboard, "/FTTH/Homepass/SummaryDetailAmountExport", vmFTTHDashboard);

        //            var columnMappings = new Dictionary<string, string>
        //            {
        //                { "Total", "Total"},
        //                { "Jan", "January"},
        //                { "Feb", "February"},
        //                { "Mar", "March"},
        //                { "Apr", "April"},
        //                { "May", "May"},
        //                { "Jun", "June"},
        //                { "Jul", "July"},
        //                { "Aug", "August"},
        //                { "Sep", "September"},
        //                { "Oct", "October"},
        //                { "Nov", "November"},
        //                { "Dec", "December"},
        //            };

        //            foreach (var col in columnMappings)
        //            {
        //                dt.Columns.Add(col.Value);
        //            }

        //            foreach (var item in data)
        //            {
        //                var row = dt.NewRow();
        //                foreach (var col in columnMappings)
        //                {
        //                    var prop = typeof(vmFTTHDashboardSummaryDetailAmount).GetProperty(col.Key);
        //                    var value = prop?.GetValue(item);

        //                    if (value is IEnumerable<int> intList && !(value is string))
        //                    {
        //                        row[col.Value] = string.Join(", ", intList);
        //                    }
        //                    else
        //                    {
        //                        row[col.Value] = value ?? DBNull.Value;
        //                    }
        //                }
        //                dt.Rows.Add(row);
        //            }
        //        }

        //        var fileBytes = GenerateExcelBytes("Homepass Daily Monitoring", dt);
        //        var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //        var fileName = "Homepass_Daily_Monitoring_Detail.xlsx";
        //        return File(fileBytes, contentType, fileName);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
        //    }
        //}

        //public static byte[] GenerateExcelBytes(string sheetName, DataTable dt)
        //{
        //    using (var workbook = new XLWorkbook())
        //    {
        //        workbook.Worksheets.Add(dt, sheetName);

        //        using (var stream = new MemoryStream())
        //        {
        //            workbook.SaveAs(stream);
        //            return stream.ToArray();
        //        }
        //    }
        //}
    }
}
