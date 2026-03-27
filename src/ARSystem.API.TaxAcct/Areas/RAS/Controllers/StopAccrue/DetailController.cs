using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.StopAccrue
{
    [Area("RAS")]
    [SubArea("StopAccrue")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DetailController(IStopAccrueSONumberDetailService SONumberDetailService) : ControllerBase
    {
        public static class ActionTokens
        {
            public const string Detail = "e0e598d2-4022-44e3-ae1f-565d4985bfd9";
        }

        [HttpGet("{trxStopAccrueID}")]
        public async Task<IActionResult> Detail(int trxStopAccrueID)
        {
            var result = await SONumberDetailService.GetList(trxStopAccrueID);
            return Ok(result);
        }
    }
}
