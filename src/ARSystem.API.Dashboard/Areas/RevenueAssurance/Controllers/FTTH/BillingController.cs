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
    public class BillingController : ControllerBase
    {
        private readonly IBillingService _IBillingService;

        public BillingController(IBillingService IBillingService)
        {
            _IBillingService = IBillingService;
        }

        [HttpPost("Statistic")]
        public async Task<IActionResult> Statistic([FromBody] vmFTTHDashboardBilling vmFTTHDashboardBilling)
        {
            var result = await _IBillingService.Statistic(vmFTTHDashboardBilling);
            return Ok(result);
        }

        [HttpPost("Summary")]
        public async Task<IActionResult> Summary([FromBody] vmFTTHDashboardBilling vmFTTHDashboardBilling)
        {
            if (vmFTTHDashboardBilling.showAmount == false)
            {
                var result = await _IBillingService.Summary(vmFTTHDashboardBilling);
                return Ok(result);
            }
            else
            {
                var result = await _IBillingService.SummaryAmount(vmFTTHDashboardBilling);
                return Ok(result);
            }
        }


        [HttpPost("SummaryExport")]
        public async Task<IActionResult> SummaryExport([FromBody] vmFTTHDashboardBilling vmFTTHDashboardBilling)
        {
            var result = await _IBillingService.Summary(vmFTTHDashboardBilling);

            var wrapper = new ApiResponseWrapper<vmFTTHDashboardSummaryBilling>
            {
                data = new ApiData<vmFTTHDashboardSummaryBilling>
                {
                    draw = 1,
                    recordsTotal = result.Count(),
                    recordsFiltered = result.Count(),
                    data = result.ToList()
                }
            };
            return Ok(wrapper);
        }

        [HttpPost("SummaryAmountExport")]
        public async Task<IActionResult> SummaryAmountExport([FromBody] vmFTTHDashboardBilling vmFTTHDashboardBilling)
        {
            var result = await _IBillingService.SummaryAmount(vmFTTHDashboardBilling);

            var wrapper = new ApiResponseWrapper<vmFTTHDashboardSummaryBillingAmount>
            {
                data = new ApiData<vmFTTHDashboardSummaryBillingAmount>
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
