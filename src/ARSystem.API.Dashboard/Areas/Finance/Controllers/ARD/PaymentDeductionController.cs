using ARSystem.API.Dashboard.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.Dashboard.FTTH;
using ARSystem.Domain.Models.ViewModels.Dashboard.ARD;
using ARSystem.Domain.Models.ViewModels.Dashboard.FTTH;
using Microsoft.AspNetCore.Mvc;
using static ARSystem.Application.Services.Modules.RestHelper.RestHelperService;
using ARSystem.Application.Interfaces.Modules.FIN.Dashboard.BADownTime;
using ARSystem.Domain.Models.ViewModels.BADownTime;
using ARSystem.Domain.Models.Datatables.FIN.StopAccrue;

namespace ARSystem.API.Dashboard.Areas.RevenueAssurance.Controllers.FTTH
{
    [ApiController]
    [Area("Dashboard")]
    [SubArea("ARD")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class PaymentDeductionController : ControllerBase
    {
        private readonly IPaymentDeductionService _IPaymentDeductionService;

        public PaymentDeductionController(IPaymentDeductionService IHomeconnectService)
        {
            _IPaymentDeductionService = IHomeconnectService;
        }

        [HttpPost("Statistic")]
        public async Task<IActionResult> Statistic([FromBody] vmPaymentDeductionDashboard vmPaymentDeductionDashboard)
        {
            var result = await _IPaymentDeductionService.Statistic(vmPaymentDeductionDashboard);
            return Ok(result);
        }

        [HttpPost("Chart")]
        public async Task<IActionResult> Chart(dtBADownTimeRequest dtBADownTimeRequest)
        {
            var rawData = await _IPaymentDeductionService.Chart(dtBADownTimeRequest);

            var result = rawData.Select(x => new
            {
                label = x.Label,
                totalItem = x.TotalItem,
                percentage = x.Percentage  // ✅ Tambahkan ini
            });

            return Ok(result);
        }

        //[HttpPost("Summary")]
        //public async Task<IActionResult> Summary([FromBody] vmFTTHDashboard vmFTTHDashboard)
        //{
        //    var result = await _IHomeconnectService.Summary(vmFTTHDashboard);
        //    return Ok(result);
        //}

        //[HttpPost("SummaryExport")]
        //public async Task<IActionResult> SummaryExport([FromBody] vmFTTHDashboard vmFTTHDashboard)
        //{
        //    var result = await _IHomeconnectService.Summary(vmFTTHDashboard);

        //    var wrapper = new ApiResponseWrapper<vmFTTHDashboardStatistic>
        //    {
        //        data = new ApiData<vmFTTHDashboardStatistic>
        //        {
        //            draw = 1,
        //            recordsTotal = result.Count(),
        //            recordsFiltered = result.Count(),
        //            data = result.ToList()
        //        }
        //    };

        //    return Ok(wrapper);
        //}

        //[HttpPost("SummaryDetail")]
        //public async Task<IActionResult> SummaryDetail([FromBody] vmFTTHDashboard vmFTTHDashboard)
        //{
        //    var result = await _IHomeconnectService.SummaryDetail(vmFTTHDashboard);
        //    return Ok(result);
        //}

        //[HttpPost("SummaryDetailExport")]
        //public async Task<IActionResult> SummaryDetailExport([FromBody] vmFTTHDashboard vmFTTHDashboard)
        //{
        //    var result = await _IHomeconnectService.SummaryDetail(vmFTTHDashboard);

        //    var wrapper = new ApiResponseWrapper<vmFTTHDashboardSummaryPercentage>
        //    {
        //        data = new ApiData<vmFTTHDashboardSummaryPercentage>
        //        {
        //            draw = 1,
        //            recordsTotal = result.Count(),
        //            recordsFiltered = result.Count(),
        //            data = result.ToList()
        //        }
        //    };
        //    return Ok(wrapper);
        //}
    }
}
