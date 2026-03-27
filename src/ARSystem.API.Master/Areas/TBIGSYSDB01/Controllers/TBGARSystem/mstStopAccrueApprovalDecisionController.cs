using ARSystem.API.Master.Controllers;
using ARSystem.API.Master.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Master.Areas.TBIGSYSDB01.Controllers.TBGARSystem
{
    [ApiController]
    [Area("TBIGSYSDB01")]
    [SubArea("TBGARSystem")]
    public class mstStopAccrueApprovalDecisionController(ImstStopAccrueApprovalDecisionService _approvalDecisionService) : GeneralController<ImstStopAccrueApprovalDecisionService, mstStopAccrueApprovalDecision>(_approvalDecisionService)
    {
        public static class ActionTokens
        {
            public const string ApprovalDecision = "d34b4cad-5035-4367-80f2-4e6553dbf389";
        }

        [HttpGet("Status/{mstStopAccrueStatusID}")]
        public async Task<IActionResult> Get(int mstStopAccrueStatusID)
        {
            var items = await _approvalDecisionService.GetListAsync(filter: f => f.MstStopAccrueStatusID == mstStopAccrueStatusID);
            return Ok(items);
        }
    }
}
