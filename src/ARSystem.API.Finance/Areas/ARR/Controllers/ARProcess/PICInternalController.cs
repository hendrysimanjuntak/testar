using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ARProcess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.ARProcess
{
    [Area("ARR")]
    [SubArea("ARProcess")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class PICInternalController : ControllerBase
    {
        private readonly IPICInternalService _picInternalService;

        public PICInternalController(IPICInternalService pICInternalService)
        {
            _picInternalService = pICInternalService;
        }
        [HttpGet]
        public async Task<IActionResult> GetPICInternalList()
        {
            var result = await _picInternalService.GetPICInternalList();
            return Ok(result);
        }
    }
}
