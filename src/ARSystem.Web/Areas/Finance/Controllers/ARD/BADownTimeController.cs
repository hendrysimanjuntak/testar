using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Application.Interfaces;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.BADownTime;
using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using ARSystem.Web.Services.DocumentService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Data;

namespace ARSystem.Web.Areas.Finance.Controllers.ARD
{
    [Area("Finance")]
    [SubArea("ARD")]
    public class BADownTimeController : Controller
    {
        private readonly ApiModulesSettings _settings;
        //private readonly IPdfService _pdfService;
        public BADownTimeController(IOptions<ApiModulesSettings> options)
        {
            _settings = options.Value;

        }

        public static class ActionTokens
        {
            //public const string Index = "35add090-688e-4f6b-a0ec-27690b9db560";
            public const string Index = "a555c086-03ee-4b46-b01e-cb7c2f914c58";
            public const string Approval = "543d809c-7265-4a76-8a74-393375e041ab";
            public const string ExportBADownTime = "9b9a6c1c-607c-461d-b8ec-60ab59876dd1";
        }


        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Views/badowntime/gridbadowntime.cshtml");
        }

        public IActionResult Approval(string ID)
        {
            return View("~/Views/badowntime/ApprovalBADowntime.cshtml");
        }



        //public async Task<IActionResult> ExportBADownTime(string CompanyID = null, string OperatorID = null, string StartPeriod = null, string EndPeriod = null, string ReqNumber = null, string StatusID = null)
        [HttpPost]
        public async Task<IActionResult> ExportBADownTime([FromBody] BADownTimeFilterModel filter)
        {
            try
            {
                // 1. Decode parameter yang perlu decoding
                if (!string.IsNullOrEmpty(filter.CompanyID))
                    filter.CompanyID = Common.DecodeBTOA(filter.CompanyID);

                if (!string.IsNullOrEmpty(filter.OperatorID))
                    filter.OperatorID = Common.DecodeBTOA(filter.OperatorID);

                if (!string.IsNullOrEmpty(filter.ReqNumber))
                    filter.ReqNumber = Common.DecodeBTOA(filter.ReqNumber);

                if (!string.IsNullOrEmpty(filter.StatusID))
                {
                    try
                    {
                        var decoded = Common.DecodeBTOA(filter.StatusID);
                        if (int.TryParse(decoded, out int statusId))
                            filter.StatusID = statusId.ToString();
                        else if (!int.TryParse(filter.StatusID, out _))
                            return BadRequest("StatusID tidak valid.");
                    }
                    catch
                    {
                        if (!int.TryParse(filter.StatusID, out _))
                            return BadRequest("StatusID tidak valid.");
                    }
                }

                // 2. Kirim request POST ke API dengan filter (bukan query string)
                var data = await Common.SendPostApiRequestAsync<vwBADownTime>(_settings.ARD,"/BADownTime/Grid",filter,HttpContext);

                // 3. Mapping kolom dan generate DataTable untuk Excel
                var columnMappings = new Dictionary<string, string>
        {
            { "requestNumber", "Request Number" },
            { "companyID", "Company" },
            { "operatorID", "Operator" },
            { "status", "Status" },
            { "activityOwner", "ActivityOwner" },
            { "submitBy", "Submit By" },
            { "createdDate", "Submit Date" }

        };

                var dt = new DataTable();
                foreach (var col in columnMappings)
                    dt.Columns.Add(col.Value);

                foreach (var item in data)
                {
                    var row = dt.NewRow();
                    foreach (var col in columnMappings)
                    {
                        var value = typeof(vwBADownTime).GetProperty(col.Key, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
                            ?.GetValue(item);
                        row[col.Value] = value ?? DBNull.Value;
                    }
                    dt.Rows.Add(row);
                }

                // 4. Export Excel
                await Common.ExportToExcel("BADownTime", dt, HttpContext);
                return new EmptyResult();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }




    }
}
