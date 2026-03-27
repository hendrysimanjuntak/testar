using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidation;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAUKReview;
using ARSystem.Application.Security;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.BAPSValidation;
using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Data;
using System.Reflection;

namespace ARSystem.Web.Areas.RevenueAssurance.Controllers.NewBAPS.BAPSValidation
{
    [Area("RevenueAssurance")]
    [SubArea("NewBAPS")]
    public class BAPSValidationController : Controller
    {
        private readonly ApiModulesSettings _settings;
        private readonly IBAPSValidationExcelService _bAPSValidationExcelService;
        public BAPSValidationController(IOptions<ApiModulesSettings> options, IBAPSValidationExcelService bAPSValidationExcelService)
        {
            _settings = options.Value;
            _bAPSValidationExcelService = bAPSValidationExcelService;
        }
        public IActionResult Index()
        {
            return View("~/Areas/RevenueAssurance/Views/NewBAPS/BAPSValidation/Index.cshtml");
        }

        public IActionResult CreateBAPS()
        {
            return View("~/Areas/RevenueAssurance/Views/NewBAPS/BAPSValidation/CreateBAPS.cshtml");
        }

        [HttpGet("ExportExcelBAPSValidation")]
        public async Task<IActionResult> ExportExcelBAPSValidation([FromQuery] dtGridBAPSValidation filter)
        {
            try
            {
                var stream = await _bAPSValidationExcelService.ExportBAPSValidationExcel(filter);
                return File(stream,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            $"BAPSValidation_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
    }
}
