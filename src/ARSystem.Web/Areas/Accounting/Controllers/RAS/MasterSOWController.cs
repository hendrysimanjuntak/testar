using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Modules.RestHelper;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Data;
using System.Text;

namespace ARSystem.Web.Areas.Accounting.Controllers.RAS
{
    [Area("Accounting")]
    [SubArea("RAS")]
    public class MasterSOWController : Controller
    {
        private readonly ApiModulesSettings _settings;
        private readonly IRestHelperService _IRestHelperService;
        public static class ActionTokens
        {
            public const string Index = "0b4798e8-6efd-474e-a969-0cb266ea35f3";
        }

        public MasterSOWController(IOptions<ApiModulesSettings> options, IRestHelperService IRestHelperService, IConfiguration config)
        {
            _settings = options.Value;
            _IRestHelperService = IRestHelperService;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Areas/Accounting/Views/RAS/MasterSOW/Index.cshtml");
        }

        public async Task<IActionResult> Edit(string Id)
        {
            try
            {
                int realId = DecryptId(Id);

                var data = await _IRestHelperService.SendPostApiRequestAsync<mstSOWTenant>(
                    _settings.RAS, "/StopAccrue/MasterSOW/Data", new { RealId = realId }
                );

                ViewBag.ID = data.FirstOrDefault()?.ID; 
                ViewBag.TenantType = data.FirstOrDefault()?.TenantType;
                ViewBag.TenantTypeCategory = data.FirstOrDefault()?.TenantTypeCategory;
                ViewBag.TenantTypeChief = data.FirstOrDefault()?.TenantTypeChief;
                ViewBag.Chief = data.FirstOrDefault()?.Chief;

                return View("~/Areas/Accounting/Views/RAS/MasterSOW/Edit.cshtml");
            }
            catch
            {
                throw;
            }
        }


        [HttpPost("ExportExcel")]
        public async Task<IActionResult> ExportDetail([FromBody] vmMasterSOW vmMasterSOW)
        {
            try
            {
                var dt = new DataTable();
                var data = await _IRestHelperService.SendPostApiRequestAsync<mstSOWTenant>(
                        _settings.RAS, "/StopAccrue/MasterSOW/SummaryExport", vmMasterSOW);

                var columnMappings = new Dictionary<string, string>
                    {
                        { "TenantType", "Tenant Type"},
                        { "TenantTypeCategory", "Tenant Type Category"},
                        { "Chief", "Recommendation Chief"},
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
                        var prop = typeof(mstSOWTenant).GetProperty(col.Key);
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

                var fileBytes = GenerateExcelBytes("Master SOW", dt);
                var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                var fileName = "Master_SOW.xlsx";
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
        private int DecryptId(string encryptedId)
        {
            var bytes = Convert.FromBase64String(encryptedId);
            return int.Parse(Encoding.UTF8.GetString(bytes));
        }
    }
}
