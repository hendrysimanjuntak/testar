using ARSystem.API.Finance.Middleware;
using ARSystem.Application.DTOs.FIN.BAPSReceiveFTTH;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceiveFTTH;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.BAPSReceiveFTTH
{
    [Area("ARD")]
    [SubArea("BAPSReceiveFTTH")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class SubmitController(IBAPSReceiveFTTHSubmitService IBAPSReceiveFTTHSubmitService) : ControllerBase
    {
        private readonly IBAPSReceiveFTTHSubmitService _bapsService = IBAPSReceiveFTTHSubmitService;

        [HttpPost("")]
        public async Task<IActionResult> Submit(trxBAPSReceiveFTTHDto data)
        {
            var result = await _bapsService.Submit(data);
            if (data.IsReceive == true)
            {
                return Ok(result).WithMessage(HttpContext, $"({data.trxFTTHReconHeaderID.Count()}) DocNumber has been received successfully.");
            }
            else
            {
                return Ok(result).WithMessage(HttpContext, $"({data.trxFTTHReconHeaderID.Count()}) DocNumber has been rejected successfully");
            }
        }
    }
}
