using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAUKReview;
using ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.BAUKReview;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.BAUKReview;
using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Data;
using System.Linq.Expressions;
using System.Text;


namespace ARSystem.Web.Areas.RevenueAssurance.Controllers.NewBAPS.BAUKReview
{
    [Area("RevenueAssurance")]
    [SubArea("NewBAPS")]
    public class BAUKReviewController : Controller
    {
        private readonly IBAUKReviewExcelService _BAUKReviewExcelService;
        public BAUKReviewController(IOptions<ApiModulesSettings> options, IBAUKReviewExcelService BAUKReviewExcelService)
        {
            _BAUKReviewExcelService = BAUKReviewExcelService;
        }

        public IActionResult Index()
        {
            return View("~/Areas/RevenueAssurance/Views/NewBAPS/BAUKReview/Index.cshtml");
        }

        [HttpGet("ExportExcelBAUKReview")]
        public async Task<IActionResult> ExportExcelBAUKReview([FromQuery] dtGridBAUKReview filter)
        {
            try
            {
                var stream = await _BAUKReviewExcelService.ExportExcelAsync(filter);
                return File(stream,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            $"BAUKReview_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
    }
}
