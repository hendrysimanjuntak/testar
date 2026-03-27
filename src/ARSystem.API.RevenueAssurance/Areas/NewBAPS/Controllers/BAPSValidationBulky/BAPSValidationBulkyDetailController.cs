using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidationBulky;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.BAPSValidationBulky
{
    [Area("NewBAPS")]
    [SubArea("BAPSValidationBulky")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class BAPSValidationBulkyDetailController : ControllerBase
    {
        private readonly IBAPSValidationBulkyDetailService _bAPSValidationBulkyDetailService;

        public BAPSValidationBulkyDetailController(IBAPSValidationBulkyDetailService bAPSValidationBulkyDetailService)
        {
            _bAPSValidationBulkyDetailService = bAPSValidationBulkyDetailService;
        }

        [HttpPost("GetEditDetailBAPSValidationBulky")]
        public async Task<IActionResult> GetEditDetailBAPSValidationBulky(long trxARSONumberGroupID)
        {
            return Ok(await _bAPSValidationBulkyDetailService.GetEditDetailBAPSValidationBulky(trxARSONumberGroupID));
        }

        [HttpPost("GetDetailBySONumberGroupID")]
        public async Task<IActionResult> GetDetailBySONumberGroupID(long trxARSONumberGroupID)
        {
            return Ok(await _bAPSValidationBulkyDetailService.GetDetailBySONumberGroupID(trxARSONumberGroupID));
        }
    }
}
