using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceive;
using ARSystem.Domain.Models.ViewModels.FIN.BAPSReceive;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.BAPSReceive
{
    [Area("ARD")]
    [SubArea("BAPSReceive")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController(IBAPSReceiveGridService _gridService) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> Grid(vmBAPSReceiveGrid filter)
        {
            if (filter.SONumberList != null && filter.SONumberList.Any())
            {
                return Ok(await _gridService.GetListWithSO(filter).ConfigureAwait(false));
            }
            else
            {
                return Ok(await _gridService.GetList(filter).ConfigureAwait(false));
            }
        }
        [HttpPost("Detail")]
        public async Task<IActionResult> Detail(vmBAPSReceiveGrid filter)
        {
            return Ok(await _gridService.GetListDetail(filter).ConfigureAwait(false));
        }
    }
}
