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
    public class DetailController(IBAPSReceiveFTTHDetailService _detailService) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> Detail(vmBAPSReceiveFTTHGrid filter)
        {
            return Ok(await _detailService.GetList(filter).ConfigureAwait(false));
        }
    }
}
