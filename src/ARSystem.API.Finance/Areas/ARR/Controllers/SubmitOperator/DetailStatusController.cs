using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.SubmitOperator;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.SubmitOperator
{
    [Area("ARR")]
    [SubArea("SubmitOperator")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DetailStatusController : ControllerBase
    {
        private readonly IDetailStatusService _detailStatusService;

        public DetailStatusController(IDetailStatusService detailStatusService)
        {
            _detailStatusService = detailStatusService;
        }

        [HttpGet]
        public async Task<IActionResult> GetStatusDetails([FromQuery] int CurrentStatusID, string CustomerID)
        {
            var result = await _detailStatusService.GetDetailStatus(CurrentStatusID, CustomerID);
            return Ok(result);
        }
    }
}
