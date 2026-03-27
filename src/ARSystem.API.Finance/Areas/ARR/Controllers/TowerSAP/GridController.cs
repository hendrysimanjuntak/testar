using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.TowerSAP;
using ARSystem.Domain.Models.ViewModels.FIN.TowerSAP;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.TowerSAP
{
    [Area("ARR")]
    [SubArea("TowerSAP")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController(ITowerSAPGridService _gridService) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> Grid(vmTowerSAP filter)
        {
            return Ok(await _gridService.GetGrid(filter).ConfigureAwait(false));
        }
    }
}
