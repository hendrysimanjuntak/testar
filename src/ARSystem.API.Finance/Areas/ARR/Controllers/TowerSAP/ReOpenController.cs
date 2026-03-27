using ARSystem.API.Finance.Middleware;
using ARSystem.Application.DTOs.FIN.TowerSAP;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.TowerSAP;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.TowerSAP
{
    [Area("ARR")]
    [SubArea("TowerSAP")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ReOpenController(ITowerSAPReOpenService service) : ControllerBase
    {
        private readonly ITowerSAPReOpenService _service = service;

        [HttpPost("")]
        public async Task<IActionResult> ReOpen(trxTowerSAPDto data)
        {
            var result = await _service.ReOpen(data);
            return Ok(result).WithMessage(HttpContext, $"The invoice has been re-opened successfully");
        }
    }
}
