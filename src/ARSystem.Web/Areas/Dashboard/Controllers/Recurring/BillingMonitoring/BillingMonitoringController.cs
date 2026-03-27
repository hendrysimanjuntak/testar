
using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Data;
using ARSystem.Web.Helper;
using System.Collections.Specialized;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.RecTsel.BillingMonitoring;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.BillingMonitoring;
using ARSystem.Application.Services.Modules.RevenueAssurance.RecTsel.BillingMonitoring;
using Microsoft.CodeAnalysis;
using Microsoft.AspNetCore.StaticFiles;
using DocumentFormat.OpenXml.Vml.Office;
using System.Web;
using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;

namespace ARSystem.Web.Areas.Dashboard.Controllers.Recurring.BillingMonitoring
{
    [Area("Dashboard")]
    [SubArea("Recurring")]
    public class BillingMonitoringController : Controller
    {
        private readonly IGridExcelService _gridExcelService;
        private readonly IGridCommerciaExcelService _gridCommercialExcelService;
        private readonly IWebHostEnvironment _env;

        public static class ActionTokens
        {
            public const string Index = "37921218-4874-424b-9a15-0e188ed5a2b6";
        }

        public BillingMonitoringController(IOptions<ApiModulesSettings> options,
            IGridExcelService gridExcelService,
            IGridCommerciaExcelService gridCommercialExcelService,
            IWebHostEnvironment env
            )
        {
            _gridExcelService = gridExcelService;
            _gridCommercialExcelService = gridCommercialExcelService;
            _env = env;
        }

        public IActionResult Index()
        {
            return View("~/Areas/Dashboard/Views/Recurring/BillingMonitoring/Index.cshtml");
        }

        [HttpGet("Detail")]
        public IActionResult Detail()
        {
            var param = HttpContext.Request.Query["params"].ToString();
            var filter = Newtonsoft.Json.JsonConvert.DeserializeObject<dtBillingMonitoring>(Common.DecodeBTOA(param));

            ViewBag.trxID = filter.BAPSID;
            ViewBag.SONumber = filter.SONumber;

            var jsonBody = Newtonsoft.Json.JsonConvert.SerializeObject(filter);
            ViewBag.paramFilter = jsonBody;
            return View("~/Areas/Dashboard/Views/Recurring/BillingMonitoring/Detail.cshtml");
        }

        [HttpGet("Grid/ExportExcel")]
        public async Task<IActionResult> ExportExcelGrid()
        {
            var param = HttpContext.Request.Query["params"].ToString();
            var filter = Newtonsoft.Json.JsonConvert.DeserializeObject<dtBillingMonitoring>(Common.DecodeBTOA(param));

            try
            {
                var stream = await _gridExcelService.ExportExcelAsync(filter);
                return File(stream,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            $"BillingMonitoring_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }

        [HttpGet("Grid/ExportExcel/Commercial")]
        public async Task<IActionResult> ExportExcelGridCommercial ()
        {
            var param = HttpContext.Request.Query["params"].ToString();
            var filter = Newtonsoft.Json.JsonConvert.DeserializeObject<dtBillingMonitoring>(Common.DecodeBTOA(param));

            try
            {
                var stream = await _gridCommercialExcelService.ExportExcelAsync(filter);
                return File(stream,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            $"BillingMonitoringCommercial_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel for Commercial Info Failed", details = ex.Message });
            }
        }

        [Route("Download/Commercial")]
        public ActionResult DownloadCommercial()
        {
            var param = HttpContext.Request.Query["params"].ToString();
            var filter = Newtonsoft.Json.JsonConvert.DeserializeObject<dtBillingMonitoring>(Common.DecodeBTOA(param));

            string FileName = "Document Not Available.pdf";
            string path = "RAS/TBiGARSys/Recurring/BillingMonitoring/Document Not Available.pdf";
            string FileContentType = GetMimeTypeFromFilename(FileName);
            string FilePath = Path.Combine(FileHelper.GetBasePath(), path);

            string folderPath = HostingHelper.GetFolderPathByEnvironment("RA", "BillingMonitoring");

            try
            {
                FileName = filter.FileName;
                FilePath = Path.Combine(FileHelper.GetBasePath(), filter.FilePath.Replace("\\", "/"));
                FileContentType = filter.ContentType;


                if (!System.IO.File.Exists(FilePath))
                {
                    FileName = "NotExist.pdf";
                    FilePath = Path.Combine(FileHelper.GetBasePath(), path);
                    FileContentType = GetMimeTypeFromFilename(FileName);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return File(FilePath.Replace("\\", "/"), FileContentType, FileName ?? "NotAvailable.pdf");
        }


        #region Private

        public static string GetMimeTypeFromFilename(string fileName)
        {
            var provider = new FileExtensionContentTypeProvider();

            if (!provider.TryGetContentType(fileName, out var contentType))
            {
                contentType = "application/octet-stream"; // default MIME
            }

            return contentType;
        }
        #endregion
    }
}
