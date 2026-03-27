using ARSystem.API.Finance.Middleware;
using ARSystem.Application.DTOs.FIN.BAPSReceive;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceive;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.BAPSReceive
{
    [Area("ARD")]
    [SubArea("BAPSReceive")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class SubmitController(IBAPSReceiveSubmitService IBAPSReceiveSubmitService) : ControllerBase
    {
        private readonly IBAPSReceiveSubmitService _bapsService = IBAPSReceiveSubmitService;

        [HttpPost("")]
        public async Task<IActionResult> Submit(trxBAPSReceiveDto data)
        {
            var result = await _bapsService.Submit(data);
            if (data.IsReceive == true)
            {
                return Ok(result).WithMessage(HttpContext, $"({data.ListValidationID.Count()}) SONumber has been received successfully.");
            }
            else
            {
                return Ok(result).WithMessage(HttpContext, $"({data.ListValidationID.Count()}) SONumber has been rejected successfully");
            }
        }
    }
}
