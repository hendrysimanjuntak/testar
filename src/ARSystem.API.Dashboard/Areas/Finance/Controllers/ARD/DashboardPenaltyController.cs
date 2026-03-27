using ARSystem.API.Dashboard.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.Dashboard.Penalty;
using ARSystem.Domain.Models.ViewModels.Dashboard.ARD;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace ARSystem.API.Dashboard.Areas.RevenueAssurance.Controllers.FTTH
{
    [ApiController]
    [Area("Dashboard")]
    [SubArea("FTTH")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DashboardPenaltyController : ControllerBase
    {
        private readonly IPenaltyService _IPenaltyService;

        public static class ActionTokens
        {
            public const string ExportExcel = "a6c1d9fa-587b-42d4-a6d6-2997d45908b3";
            public const string ExportExcelMonth = "1e67d25c-5b29-4d84-bb34-2d85af8da081";
            public const string Chart = "512e4112-6407-46ab-8b0b-9dacdd41149e";
            public const string Summary = "e88a240d-12cc-400e-bd2f-0c3410e19a14";
            public const string SummaryDetail = "cd955539-2a9a-419d-9ba3-bdd81e9b07d5";
        }

        public DashboardPenaltyController(IPenaltyService IPenaltyService)
        {
            _IPenaltyService = IPenaltyService;
        }


        [HttpPost("ExportExcel")]
        public async Task<IActionResult> Export([FromBody] vmDashboardPenalty vmDashboardPenalty)
        {
            try
            {
                var fileBytes = await _IPenaltyService.ExportSummaryExcel(vmDashboardPenalty);
                var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                var fileName = "Summary Penalty.xlsx";

                return File(fileBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }

        [HttpPost("ExportExcelMonth")]
        public async Task<IActionResult> ExportMonth([FromBody] vmDashboardPenalty vmDashboardPenalty)
        {
            try
            {
                var fileBytes = await _IPenaltyService.ExportSummaryMonthExcel(vmDashboardPenalty);
                var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                var fileName = "Summary Detail Per-Month.xlsx";

                return File(fileBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }

        [HttpPost("Chart")]
        public async Task<IActionResult> Chart(vmDashboardPenalty vmDashboardPenalty)
        {
            var rawData = await _IPenaltyService.Chart(vmDashboardPenalty);

            var result = rawData.Select(x => new
            {
                customerID = x.CustomerID,
                percentage = x.Percentage
            });

            return Ok(result);
        }

        [HttpPost("Summary")]
        public async Task<IActionResult> Summary([FromBody] vmDashboardPenalty vmDashboardPenalty)
        {
            var result = await _IPenaltyService.Summary(vmDashboardPenalty);
            return Ok(result);
        }


        [HttpPost("SummaryDetail")]
        public async Task<IActionResult> SummaryDetail([FromBody] vmDashboardPenalty vmDashboardPenalty)
        {
            var result = await _IPenaltyService.SummaryDetail(vmDashboardPenalty);
            return Ok(result);
        }

        
    }
}
