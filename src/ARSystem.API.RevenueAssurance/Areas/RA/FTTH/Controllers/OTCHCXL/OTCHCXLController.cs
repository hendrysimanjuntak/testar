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
    public class OTCHCXLController : ControllerBase
    {
        private readonly IOTCHCXLService _IOTCHCXLService;

        public OTCHCXLController(IOTCHCXLService IOTCHCXLService)
        {
            _IOTCHCXLService = IOTCHCXLService;
        }

        [HttpPost("Summary")]
        public async Task<IActionResult> Summary([FromBody] vmFTTHOTCHXCL vmFTTHOTCHXCL)
        {
            var result = await _IOTCHCXLService.Summary(vmFTTHOTCHXCL);
            return Ok(result);
        }

        [HttpPost("ExportExcel")]
        public async Task<IActionResult> ExportExcel([FromBody] vmFTTHOTCHXCL vmFTTHOTCHXCL)
        {
            var fileBytes = await _IOTCHCXLService.ExportExcel(vmFTTHOTCHXCL);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTCHCXL.xlsx");
        }

        [HttpPost("DeletePO")]
        public async Task<IActionResult> DeletePO([FromBody] vmDeletePO vmDeletePO)
        {
            var result = await _IOTCHCXLService.DeletePO(vmDeletePO);
            return Ok(result);
        }
    }
}
