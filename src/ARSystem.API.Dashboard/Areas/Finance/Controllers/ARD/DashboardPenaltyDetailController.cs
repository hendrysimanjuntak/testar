using ARSystem.API.Dashboard.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.Dashboard.Penalty;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.Dashboard.FTTH;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Modules.RevenueAssurance.Dashboard.FTTH;
using ARSystem.Domain.Models.ViewModels.Dashboard.ARD;
using ARSystem.Domain.Models.ViewModels.Dashboard.FTTH;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using static ARSystem.Application.Services.Modules.RestHelper.RestHelperService;

namespace ARSystem.API.Dashboard.Areas.RevenueAssurance.Controllers.FTTH
{
    [ApiController]
    [Area("Dashboard")]
    [SubArea("FTTH")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DashboardPenaltyDetailController : ControllerBase
    {
        private readonly IPenaltyDetailService _IPenaltyDetailService;

        public static class ActionTokens
        {
            public const string Detail = "31da445b-79ab-4974-8a04-4da569786517";
            public const string DetailAll = "9aa47f69-78dd-42dd-9c42-ce08bc037fec";
            public const string ExportExcel = "48e9fb62-803e-4f5b-b820-c1dd8d9a9632";
            public const string ExportExcelMonth = "c2ca43cb-96cb-4a63-8bef-41ed40ec517e";
        }
        public DashboardPenaltyDetailController(IPenaltyDetailService penaltyDetailService)
        {
            _IPenaltyDetailService = penaltyDetailService;
        }

        [HttpPost("Detail")]
        public async Task<IActionResult> Detail([FromBody] vmDashboardPenalty vmDashboardPenalty)
        {
            var result = await _IPenaltyDetailService.GetDetailAsync(vmDashboardPenalty);
            return Ok(result);
        }

        [HttpPost("DetailAll")]
        public async Task<IActionResult> DetailAll([FromBody] vmDashboardPenalty vmDashboardPenalty)
        {
            var result = await _IPenaltyDetailService.GetDetailAllAsync(vmDashboardPenalty);
            return Ok(result);
        }

        [HttpPost("ExportExcel")]
        public async Task<IActionResult> ExportExcel([FromBody] vmDashboardPenalty vmDashboardPenalty)
        {
            try
            {
                var fileBytes = await _IPenaltyDetailService.ExportExcelAsync(vmDashboardPenalty);
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Penalty Detail.xlsx");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }

        [HttpPost("ExportExcelMonth")]
        public async Task<IActionResult> ExportExcelMonth([FromBody] vmDashboardPenalty vmDashboardPenalty)
        {
            try
            {
                var fileBytes = await _IPenaltyDetailService.ExportExcelMonthAsync(vmDashboardPenalty);
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Summary Detail Per-Month.xlsx");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
    }
}
