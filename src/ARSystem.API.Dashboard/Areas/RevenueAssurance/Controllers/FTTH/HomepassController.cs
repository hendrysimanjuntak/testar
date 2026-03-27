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
    public class HomepassController : ControllerBase
    {
        private readonly IHomepassService _IHomepassService;

        public HomepassController(IHomepassService IHomepassService)
        {
            _IHomepassService = IHomepassService;
        }

        [HttpPost("Statistic")]
        public async Task<IActionResult> Statistic([FromBody] vmFTTHDashboard vmFTTHDashboard)
        {
            var result = await _IHomepassService.Statistic(vmFTTHDashboard);
            return Ok(result);
        }

        [HttpPost("Chart")]
        public async Task<IActionResult> Chart(vmFTTHDashboard vmFTTHDashboard)
        {
            var rawData = await _IHomepassService.Chart(vmFTTHDashboard);

            var result = rawData.Select(x => new
            {
                month = x.Month,
                totalAmount = x.TotalAmount,
                totalItem = x.TotalItem
            });

            return Ok(result);
        }

        [HttpPost("Summary")]
        public async Task<IActionResult> Summary([FromBody] vmFTTHDashboard vmFTTHDashboard)
        {
            var result = await _IHomepassService.Summary(vmFTTHDashboard);
            return Ok(result);
        }

        [HttpPost("SummaryExport")]
        public async Task<IActionResult> SummaryExport([FromBody] vmFTTHDashboard vmFTTHDashboard)
        {
            var result = await _IHomepassService.Summary(vmFTTHDashboard);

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
            if (vmFTTHDashboard.showAmount == false)
            {
                var result = await _IHomepassService.SummaryDetail(vmFTTHDashboard);
                return Ok(result);
            }
            else
            {
                var result = await _IHomepassService.SummaryDetailAmount(vmFTTHDashboard);
                return Ok(result);
            }
        }

        [HttpPost("SummaryDetailExport")]
        public async Task<IActionResult> SummaryDetailExport([FromBody] vmFTTHDashboard vmFTTHDashboard)
        {
            var result = await _IHomepassService.SummaryDetail(vmFTTHDashboard);

            var wrapper = new ApiResponseWrapper<vmFTTHDashboardSummaryDetail>
            {
                data = new ApiData<vmFTTHDashboardSummaryDetail>
                {
                    draw = 1,
                    recordsTotal = result.Count(),
                    recordsFiltered = result.Count(),
                    data = result.ToList()
                }
            };
            return Ok(wrapper);
        }

        [HttpPost("SummaryDetailAmountExport")]
        public async Task<IActionResult> SummaryDetailAmountExport([FromBody] vmFTTHDashboard vmFTTHDashboard)
        {
            var result = await _IHomepassService.SummaryDetailAmount(vmFTTHDashboard);

            var wrapper = new ApiResponseWrapper<vmFTTHDashboardSummaryDetailAmount>
            {
                data = new ApiData<vmFTTHDashboardSummaryDetailAmount>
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
