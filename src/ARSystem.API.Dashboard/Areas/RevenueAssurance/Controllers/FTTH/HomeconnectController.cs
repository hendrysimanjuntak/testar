using ARSystem.API.Dashboard.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.Dashboard.FTTH;
using ARSystem.Domain.Models.ViewModels.Dashboard.FTTH;
using Microsoft.AspNetCore.Mvc;
using static ARSystem.Application.Services.Modules.RestHelper.RestHelperService;

namespace ARSystem.API.Dashboard.Areas.RevenueAssurance.Controllers.FTTH
{
    [ApiController]
    [Area("Dashboard")]
    [SubArea("FTTH")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class HomeconnectController : ControllerBase
    {
        private readonly IHomeconnectService _IHomeconnectService;

        public HomeconnectController(IHomeconnectService IHomeconnectService)
        {
            _IHomeconnectService = IHomeconnectService;
        }

        [HttpPost("Statistic")]
        public async Task<IActionResult> Statistic([FromBody] vmFTTHDashboard vmFTTHDashboard)
        {
            var result = await _IHomeconnectService.Statistic(vmFTTHDashboard);
            return Ok(result);
        }

        [HttpPost("Chart")]
        public async Task<IActionResult> Chart(vmFTTHDashboard vmFTTHDashboard)
        {
            var rawData = await _IHomeconnectService.Chart(vmFTTHDashboard);

            var result = rawData.Select(x => new
            {
                label = x.Label,
                totalItem = x.TotalItem
            });

            return Ok(result);
        }

        [HttpPost("Summary")]
        public async Task<IActionResult> Summary([FromBody] vmFTTHDashboard vmFTTHDashboard)
        {
            var result = await _IHomeconnectService.Summary(vmFTTHDashboard);
            return Ok(result);
        }

        [HttpPost("SummaryExport")]
        public async Task<IActionResult> SummaryExport([FromBody] vmFTTHDashboard vmFTTHDashboard)
        {
            var result = await _IHomeconnectService.Summary(vmFTTHDashboard);

            var wrapper = new ApiResponseWrapper<vmFTTHDashboardStatistic>
            {
                data = new ApiData<vmFTTHDashboardStatistic>
                {
                    draw = 1,
                    recordsTotal = result.Count(),
                    recordsFiltered = result.Count(),
                    data = result.ToList()
                }
            };

            return Ok(wrapper);
        }

        [HttpPost("SummaryDetail")]
        public async Task<IActionResult> SummaryDetail([FromBody] vmFTTHDashboard vmFTTHDashboard)
        {
            var result = await _IHomeconnectService.SummaryDetail(vmFTTHDashboard);
            return Ok(result);
        }

        [HttpPost("SummaryDetailExport")]
        public async Task<IActionResult> SummaryDetailExport([FromBody] vmFTTHDashboard vmFTTHDashboard)
        {
            var result = await _IHomeconnectService.SummaryDetail(vmFTTHDashboard);

            var wrapper = new ApiResponseWrapper<vmFTTHDashboardSummaryPercentage>
            {
                data = new ApiData<vmFTTHDashboardSummaryPercentage>
                {
                    draw = 1,
                    recordsTotal = result.Count(),
                    recordsFiltered = result.Count(),
                    data = result.ToList()
                }
            };
            return Ok(wrapper);
        }
    }
}
