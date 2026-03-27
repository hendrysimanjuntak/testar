using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Modules.RAS.ApprovalException;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.ApprovalException
{
    [Area("RAS")]
    [SubArea("ApprovalException")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DetailController(IApprovalExceptionDetailService ApprovalExceptionDetailService) : ControllerBase
    {
        [HttpGet("{ID}")]
        public async Task<IActionResult> Detail(int ID)
        {
            var result = await ApprovalExceptionDetailService.GetData(ID);
            return Ok(result);
        }

        [HttpGet("SONumbException/{ID}")]
        public async Task<IActionResult> DetailSONumb(int ID)
        {
            var result = await ApprovalExceptionDetailService.GetSONumbExceptionDetail(ID);
            return Ok(result);
        }
    }
}
