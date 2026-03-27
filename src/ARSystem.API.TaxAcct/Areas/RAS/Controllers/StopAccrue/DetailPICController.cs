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
    public class DetailPICController(IvwStopAccrueDetailPICService _detailPICService) : ControllerBase
    {
        public static class ActionTokens
        {
            public const string DetailPIC = "ff8be44f-d326-42a3-ad59-0bdb648238dc";
        }        

        [HttpGet]
        public async Task<IActionResult> DetailPIC()
        {
            var result = await _detailPICService.GetListAsync();
            return Ok(result);
        }
    }
}
