using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.CheckingDocument
{
    [Area("NewBAPS")]
    [SubArea("CheckingDocument")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ReceiveController(IvwRAReceiveDocumentBAUKService vwRAReceiveDocumentBAUKService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetReceiveBySonumb(string SONumber)
        {
            var result = await vwRAReceiveDocumentBAUKService.GetListAsync(f => f.SONumber == SONumber);
            return Ok(result);
        }
    }
}
