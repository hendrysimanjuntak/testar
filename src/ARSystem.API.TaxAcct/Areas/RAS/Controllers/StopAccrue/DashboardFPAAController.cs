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
    public class DashboardFPAAController(IStopAccrueDashboardFPAAService _dashboardFPAAService) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetDashBoardData()
        {
            var result = _dashboardFPAAService.GetList();
            return Ok(result);
        }
    }
}
