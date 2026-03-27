using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceiveFTTH;
using ARSystem.Domain.Models.ViewModels.FIN.BAPSReceiveFTTH;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.BAPSReceiveFTTH
{
    [Area("ARD")]
    [SubArea("BAPSReceiveFTTH")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController(IBAPSReceiveFTTHGridService _gridService) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> Grid(vmBAPSReceiveFTTHGrid filter)
        {
            return Ok(await _gridService.GetList(filter).ConfigureAwait(false));
        }
    }
}
