using ARSystem.API.Dashboard.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.Dashboard.Penalty;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.Dashboard.FTTH;
using ARSystem.Domain.Models.ViewModels.Dashboard.ARD;
using ARSystem.Domain.Models.ViewModels.Dashboard.FTTH;
using Microsoft.AspNetCore.Mvc;
using static ARSystem.Application.Services.Modules.RestHelper.RestHelperService;

namespace ARSystem.API.Dashboard.Areas.RevenueAssurance.Controllers.FTTH
{
    [ApiController]
    [Area("Dashboard")]
    [SubArea("FTTH")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DashboardPenaltyMonthController : ControllerBase
    {
        private readonly IPenaltyService _IPenaltyService;

        public static class ActionTokens
        {
            public const string SummaryMonth = "6562e13e-f16e-4a4d-aa62-3f48a0e1afcd";
            public const string BarChart = "bd1877a2-5150-43f9-a6b1-95123eef41ff";
        }

        public DashboardPenaltyMonthController(IPenaltyService IPenaltyService)
        {
            _IPenaltyService = IPenaltyService;
        }

        [HttpPost("SummaryMonth")]
        public async Task<IActionResult> SummaryMonth([FromBody] vmDashboardPenalty vmDashboardPenalty)
        {
            var result = await _IPenaltyService.SummaryMonth(vmDashboardPenalty);
            return Ok(result);
        }

        [HttpPost("BarChart")]
        public async Task<IActionResult> BarChart([FromBody] vmDashboardPenalty vmDashboardPenalty)
        {
            if (vmDashboardPenalty == null)
                return BadRequest("Request body tidak terbaca. Pastikan JSON sesuai vmDashboardPenalty.");

            var rawData = await _IPenaltyService.SummaryMonth(vmDashboardPenalty);

            var result = rawData.Select(x => new
            {
                month = x.Month,
                percentage = x.Percentage
            });

            return Ok(result);
        }

    }
}
