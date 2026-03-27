using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.ReconcileTelkom;
using ARSystem.Domain.Models.ViewModels.FTTH.ReconcileTelkom;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.ReconcileTelkom
{
    [ApiController]
    [Area("RA")]
    [SubArea("FTTH")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ReconcileTelkomDetailController : ControllerBase
    {
        private readonly IReconcileTelkomDetailService _IReconcileTelkomDetailService;

        public ReconcileTelkomDetailController(IReconcileTelkomDetailService IReconcileTelkomDetailService)
        {
            _IReconcileTelkomDetailService = IReconcileTelkomDetailService;
        }

        [HttpPost("DetailSummary")]
        public async Task<IActionResult> DetailSummary([FromBody] vmReconTelkom vmReconTelkom)
        {
                var result = await _IReconcileTelkomDetailService.DetailSummary(vmReconTelkom);
                return Ok(result);
        }

        [HttpPost("ExportExcel")]
        public async Task<IActionResult> ExportExcel([FromBody] vmReconTelkom vmReconTelkom)
        {
                var fileBytes = await _IReconcileTelkomDetailService.ExportExcel(vmReconTelkom);
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTCHCXL.xlsx");
        }
    }
}