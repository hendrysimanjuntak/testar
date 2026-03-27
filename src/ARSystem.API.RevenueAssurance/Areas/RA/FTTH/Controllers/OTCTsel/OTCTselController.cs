using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.OTCTsel;
using ARSystem.Domain.Models.ViewModels.FTTH.OTCTsel;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.OTCTsel
{
    [ApiController]
    [Area("RA")]
    [SubArea("FTTH")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class OTCTselController : ControllerBase
    {
        private readonly IOTCTselService _IOTCTselService;

        public OTCTselController(IOTCTselService IOTCTselService)
        {
            _IOTCTselService = IOTCTselService;
        }

        [HttpPost("Summary")]
        public async Task<IActionResult> Summary([FromBody] vmFTTHOTCTSel vmFTTHOTCTSel)
        {
            var result = await _IOTCTselService.Summary(vmFTTHOTCTSel);
            return Ok(result);
        }

        [HttpPost("GetLog")]
        public async Task<IActionResult> GetLog([FromBody] vmGetLogByHeaderID vm)
        {
            var result = await _IOTCTselService.GetLog(vm);
            return Ok(result);
        }

        [HttpPost("ExportExcel")]
        public async Task<IActionResult> ExportExcel([FromBody] vmFTTHOTCTSel vmFTTHOTCTSel)
        {
            var fileBytes = await _IOTCTselService.ExportExcel(vmFTTHOTCTSel);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTCHCXL.xlsx");
        }
    }
}
