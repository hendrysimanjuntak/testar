using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS;
using Castle.Core.Resource;
using Microsoft.AspNetCore.Mvc;
using SecureAccessServiceReference;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers
{
    [Area("NewBAPS")]
    [SubArea("Action")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ActionListController(IActionListService actionListService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetActionList(int currentActivityID, int moduleID)
        {
            var response = await actionListService.GetNextStepList(currentActivityID, moduleID);
            return Ok(response);
        }
    }
}
