using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Modules.RAS.ApprovalException;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.ApprovalException
{
    [Area("RAS")]
    [SubArea("ApprovalException")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ApprovalController(IApprovalExceptionService IApprovalExceptionService) : ControllerBase
    {
        [HttpPut("SubmitApproval")]
        public async Task<IActionResult> SubmitApprovalRequest(trxApprovalException dataApproval)
        {
            var result = await IApprovalExceptionService.SubmitApproval(dataApproval);
            var message = dataApproval.Decision == "Approve" ? "Data has been approved" :
                          dataApproval.Decision == "Reject" ? "Data has been rejected" : "";
            return Ok(result).WithMessage(HttpContext, message);
        }
    }
}
