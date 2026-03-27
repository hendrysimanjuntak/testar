using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.TowerSAP
{
    [Area("ARR")]
    [SubArea("TowerSAP")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DocumentPaymentController(IstgTRStatusPenerimaanPembayaranService _IstgTRStatusPenerimaanPembayaranService) : ControllerBase
    {
        [HttpGet("")]
        public async Task<IActionResult> DocumentPayment()
        {
            var list = await _IstgTRStatusPenerimaanPembayaranService.GetListAsync().ConfigureAwait(false);

            var result = list
                .Select(x => new
                {
                    x.DocumentPayment
                })
                .Distinct();

            return Ok(result);
        }
    }
}
