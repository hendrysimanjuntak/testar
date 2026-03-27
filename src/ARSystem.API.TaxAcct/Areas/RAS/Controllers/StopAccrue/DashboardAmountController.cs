using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.StopAccrue
{
    [Area("RAS")]
    [SubArea("StopAccrue")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DashboardAmountController(IStopAccrueDashboardAmountService _dashboardAmountService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetDashBoardData()
        {
            var result = await _dashboardAmountService.GetByUserDirectorate().ConfigureAwait(false);
            return Ok(result);
        }
		[HttpGet("{requestorID}")]
		public async Task<IActionResult> GetDataByRequestorID(string requestorID)
		{
			var result = await _dashboardAmountService.GetByRequestorDirectorate(requestorID).ConfigureAwait(false);
			return Ok(result);
		}
	}
}
