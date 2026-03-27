using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers
{
    [Area("NewBAPS")]
    [SubArea("LogActivity")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class LogActivityController(ILogActivityService logActivityService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult>GetLog(long trxARSONumberGroupID, string SONumber)
        {
            var response = await logActivityService.GetARLogActivity(trxARSONumberGroupID, SONumber);
            return Ok(response);
        }
    }
}
