using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.AdjustAmountApproval;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Domain.Models.ViewModels.AdjustAmountApproval;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.AdjustAmountApproval
{
    [Area("NewBAPS")]
    [SubArea("AdjustAmountApproval")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class AdjustAmountApprovalRequestController : ControllerBase
    {
        private readonly IAdjustAmountApprovalRequestService _service;

        public AdjustAmountApprovalRequestController(IAdjustAmountApprovalRequestService service)
        {
            _service = service;
        }

        [HttpPost("Approve")]
        public async Task<IActionResult> Approve([FromBody] vmListApprovalIds IDs)
        {
            var result = await _service.Approve(IDs);
            return Ok(result);
        }

        [HttpPost("Reject")]
        public async Task<IActionResult> Reject([FromBody] vmListApprovalIds IDs)
        {
            var result = await _service.Reject(IDs);
            return Ok(result);

        }
    }
}