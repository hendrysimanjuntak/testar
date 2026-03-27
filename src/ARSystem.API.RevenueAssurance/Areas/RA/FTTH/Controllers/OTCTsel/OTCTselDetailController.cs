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
    public class OTCTselDetailController : ControllerBase
    {
        private readonly IOTCTselDetailService _IOTCTselDetailService;

        public OTCTselDetailController(IOTCTselDetailService IOTCTselDetailService)
        {
            _IOTCTselDetailService = IOTCTselDetailService;
        }

        [HttpPost("ExportExcel")]
        public async Task<IActionResult> ExportExcel([FromBody] vmFTTHOTCTSel vmFTTHOTCTSel)
        {
                var fileBytes = await _IOTCTselDetailService.ExportExcel(vmFTTHOTCTSel);
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTCHCXL Detail.xlsx");
        }

        [HttpPost("SaveDetail")]
        public async Task<IActionResult> SaveDetail([FromBody] vmFTTHOTCTselSubmit vm)
        {
                var result = await _IOTCTselDetailService.SaveDetail(vm);
                return Ok(result);
        }
    }
}