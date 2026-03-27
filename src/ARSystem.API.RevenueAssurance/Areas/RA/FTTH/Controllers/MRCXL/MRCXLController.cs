using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.MRCXL;
using ARSystem.Domain.Models.ViewModels.FTTH.MRCXL;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.MRCXL
{
    [ApiController]
    [Area("RA")]
    [SubArea("FTTH")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class MRCXLController : ControllerBase
    {
        private readonly IMRCXLService _IMRCXLService;

        public MRCXLController(IMRCXLService IMRCXLService)
        {
            _IMRCXLService = IMRCXLService;
        }

        [HttpPost("Summary")]
        public async Task<IActionResult> Summary([FromBody] vmMRCXL vmMRCXL)
        {
            var result = await _IMRCXLService.Summary(vmMRCXL);
            return Ok(result);
        }

        [HttpPost("HomepassDetail")]
        public async Task<IActionResult> HomepassDetail([FromBody] vmMRCXL vmMRCXL)
        {
            var result = await _IMRCXLService.HomepassDetail(vmMRCXL);
            return Ok(result);
        }

        [HttpPost("ExportExcel")]
        public async Task<IActionResult> ExportExcel([FromBody] vmMRCXL vmMRCXL)
        {
            var fileBytes = await _IMRCXLService.ExportExcel(vmMRCXL);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTCHCXL.xlsx");
        }

        [HttpPost("ExportExcelDetail")]
        public async Task<IActionResult> ExportExcelDetail([FromBody] vmMRCXL vmMRCXL)
        {
            var fileBytes = await _IMRCXLService.ExportExcel(vmMRCXL);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTCHCXL.xlsx");
        }

        [HttpPost("Recalculate")]
        public async Task<IActionResult> Recalculate([FromBody] vmRecalculateMRC vmRecalculateMRC)
        {
            var result = await _IMRCXLService.Recalculate(vmRecalculateMRC);
            return Ok(result);
        }
    }
}
