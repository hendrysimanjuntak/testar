using ARSystem.API.Dashboard.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Dashboard.Areas.RevenueAssurance.Controllers.FTTH
{
    [ApiController]
    [Area("Dashboard")]
    [SubArea("FTTH")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ClusterController(IvwFTTHClusterService ivwFTTHClusterService) : ControllerBase
    {
        [HttpGet("")]
        public  async Task <IActionResult> GetClusterList()
        {
            return Ok(await ivwFTTHClusterService.GetListAsync().ConfigureAwait(false));
        }


    }
}
