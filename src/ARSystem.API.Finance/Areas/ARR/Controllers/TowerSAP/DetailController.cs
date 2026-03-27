using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.TowerSAP;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.TowerSAP
{
    [Area("ARR")]
    [SubArea("TowerSAP")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DetailController(ITowerSAPDetailService _ITowerSAPDetailService) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> GetData([FromBody] long ID)
        {
            var data = await _ITowerSAPDetailService.GetData(ID);
            return Ok(data);
        }
    }
}
