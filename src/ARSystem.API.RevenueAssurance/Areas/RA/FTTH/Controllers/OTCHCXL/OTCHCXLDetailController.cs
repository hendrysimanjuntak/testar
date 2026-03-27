using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.OTXHCXL;
using ARSystem.Domain.Models.ViewModels.FTTH.OTCHCXL;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.OTCHCXL
{
    [ApiController]
    [Area("RA")]
    [SubArea("FTTH")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class OTCHCXLDetailController : ControllerBase
    {
        private readonly IOTCHCXLDetailService _IOTCHCXLDetailService;

        public OTCHCXLDetailController(IOTCHCXLDetailService IOTCHCXLDetailService)
        {
            _IOTCHCXLDetailService = IOTCHCXLDetailService;
        }

        [HttpPost("DetailSummary")]
        public async Task<IActionResult> DetailSummary([FromBody] vmFTTHOTCHXCL vmFTTHOTCHXCL)
        {
            var result = await _IOTCHCXLDetailService.DetailSummary(vmFTTHOTCHXCL);
            return Ok(result);
        }

        [HttpPost("ExportExcel")]
        public async Task<IActionResult> ExportExcel([FromBody] vmFTTHOTCHXCL vmFTTHOTCHXCL)
        {
            var fileBytes = await _IOTCHCXLDetailService.ExportExcel(vmFTTHOTCHXCL);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTCHCXL Detail.xlsx");
        }

        [HttpPost("SaveDetail")]
        public async Task<IActionResult> SaveAdjustAmount([FromForm] vmFTTHOTCHCXLSaveDetail vmFTTHOTCHCXLSaveDetail)
        {
            var result = await _IOTCHCXLDetailService.SaveDetail(vmFTTHOTCHCXLSaveDetail);
            return Ok(result);
        }
    }
}
