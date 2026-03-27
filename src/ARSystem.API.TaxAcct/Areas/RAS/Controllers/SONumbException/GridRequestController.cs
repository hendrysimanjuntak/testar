using System.Text;
using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.SONumbException;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.SONumbException
{
    [Area("RAS")]
    [SubArea("SONumbException")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridRequestController(ISONumbExceptionGridRequestService _gridService, IvwSONumbExceptionLogService _logService) : ControllerBase
    {
        [HttpGet("")]
        public async Task<IActionResult> GridRequest()
        {
            return Ok(await _gridService.GetList().ConfigureAwait(false));
        }
        [HttpGet("Log")]
        public async Task<IActionResult> Log(int ID)
        {
            var result = await _logService.GetListAsync(filter: f => f.trxSONumbExceptionID == ID, orderBy: o => o.OrderByDescending(o => o.ActionDate));
            return Ok(result);
        }
    }
}
