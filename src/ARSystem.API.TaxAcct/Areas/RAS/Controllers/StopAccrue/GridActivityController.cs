using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.StopAccrue
{
    [Area("RAS")]
    [SubArea("StopAccrue")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridActivityController(IvwStopAccrueActivityService _gridActivityService) : ControllerBase
    {
        public static class ActionTokens
        {
            public const string GridActivity = "038e42a8-ee23-4889-9c7c-5c91b6ae18f2";
        }

        [HttpGet("{trxStopAccrueID}")]
        public async Task<IActionResult> GridActivity(int trxStopAccrueID)
        {
            var result = await _gridActivityService.GetListAsync(filter: f => f.TrxStopAccrueID == trxStopAccrueID, orderBy: o => o.OrderByDescending(o =>o.CreatedDate));
            return Ok(result);
        }
    }
}
