using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.SubmitOperator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.SubmitOperator
{
    [Area("ARR")]
    [SubArea("SubmitOperator")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class SubmitOperatorDetailController : ControllerBase
    {
        private readonly ISubmitOperatorDetailService submitOperatorDetailService;

        public SubmitOperatorDetailController(ISubmitOperatorDetailService _submitOperatorDetailService)
        {
            submitOperatorDetailService = _submitOperatorDetailService;
        }
        [HttpGet]
        public async Task<IActionResult> GetSubmitOperatorDetail([FromQuery] long trxInvoiceID)
        {
            var result = await submitOperatorDetailService.GetSubmitOperatorDetail(trxInvoiceID);
            return Ok(result);
        }
    }
}
