using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.StopAccrue
{
    [Area("RAS")]
    [SubArea("StopAccrue")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ApprovalController(IStopAccrueApprovalService IStopAccrueApprovalService) : ControllerBase
    {
        public static class ActionTokens
        {
            public const string SubmitApprovalRequest = "9c47396a-7481-4f1a-8b8e-769a16157540";
            public const string SubmitApprovalPIC = "67aa6367-67c0-4d4f-8cf0-e6009b5163ca";
            public const string SubmitApprovalPanelling = "28ddcf08-2496-41c4-a5c9-e06e568d5731";
        }

        [HttpPut("SubmitApprovalRequest")]
        public async Task<IActionResult> SubmitApprovalRequest(vmStopAccrueApproval dataApproval)
        {
            var result = await IStopAccrueApprovalService.SubmitApprovalRequest(dataApproval);
            var message = dataApproval.Decision == "approve" ? "Data has been approved" :
                          dataApproval.Decision == "feedback" ? "Feedback has been sent" :
                          dataApproval.Decision == "reject" ? "Data has been rejected" : "Success";
            return Ok(result).WithMessage(HttpContext, message);
        }

        [HttpPut("SubmitApprovalPIC")]
        public async Task<IActionResult> SubmitApprovalPIC(vmStopAccrueApproval dataApproval)
        {
            var result = await IStopAccrueApprovalService.SubmitApprovalPIC(dataApproval);
            var message = dataApproval.Decision == "approve" ? "Data has been approved" :
                          dataApproval.Decision == "feedback" ? "Feedback has been sent" :
                          dataApproval.Decision == "reject" ? "Data has been rejected" : "Success";
            return Ok(result).WithMessage(HttpContext, message);
        }

        [HttpPut("SubmitApprovalPanelling")]
        public async Task<IActionResult> SubmitApprovalPanelling(vmStopAccrueApproval dataApproval)
        {
            var result = await IStopAccrueApprovalService.SubmitApprovalPanneling(dataApproval);
            var message = dataApproval.Decision == "approve" ? "Data has been approved" :
                          dataApproval.Decision == "feedback" ? "Feedback has been sent" :
                          dataApproval.Decision == "reject" ? "Data has been rejected" : "Success";
            return Ok(result).WithMessage(HttpContext, message);
        }

    }
}
