using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.ReconcileTelkom;
using ARSystem.Domain.Models.ViewModels.FTTH.OTCTsel;
using ARSystem.Domain.Models.ViewModels.FTTH.ReconcileTelkom;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.ReconcileTelkom
{
    [ApiController]
    [Area("RA")]
    [SubArea("FTTH")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ReconcileTelkomController : ControllerBase
    {
        private readonly IReconcileTelkomService _IReconcileTelkomService;

        public ReconcileTelkomController(IReconcileTelkomService IReconcileTelkomService)
        {
            _IReconcileTelkomService = IReconcileTelkomService;
        }

        [HttpPost("Summary")]
        public async Task<IActionResult> Summary([FromBody] vmReconTelkom vmReconTelkom)
        {
                var result = await _IReconcileTelkomService.Summary(vmReconTelkom);
                return Ok(result);
        }

        [HttpPost("ExportExcel")]
        public async Task<IActionResult> ExportExcel([FromBody] vmReconTelkom vmReconTelkom)
        {
                var fileBytes = await _IReconcileTelkomService.ExportExcel(vmReconTelkom);
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTCHCXL.xlsx");
        }

        [HttpPost("DeleteRecon")]
        public async Task<IActionResult> DeleteRecon([FromBody] vmDeleteRecon vmDeleteRecon)
        {
                var result = await _IReconcileTelkomService.DeleteRecon(vmDeleteRecon);
                return Ok(result);
        }

        [HttpPost("GetLog")]
        public async Task<IActionResult> GetLog([FromBody] vmReconTelkom vm)
        {
            var result = await _IReconcileTelkomService.GetLog(vm);
            return Ok(result);
        }
    }
}