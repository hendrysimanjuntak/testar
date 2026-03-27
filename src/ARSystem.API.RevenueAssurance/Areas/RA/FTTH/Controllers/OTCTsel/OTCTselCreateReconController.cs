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
    public class OTCTselCreateReconController : ControllerBase
    {
        private readonly IOTCTselCreateReconService _IOTCTselCreateReconService;

        public OTCTselCreateReconController(IOTCTselCreateReconService IOTCTselCreateReconService)
        {
            _IOTCTselCreateReconService = IOTCTselCreateReconService;
        }

        [HttpPost("PreviewSONumber")]
        public async Task<IActionResult> PreviewSONumber([FromBody] vmFTTHOTCTSel vm)
        {
            var result = await _IOTCTselCreateReconService.PreviewSONumber(vm);
            return Ok(result);
        }

        [HttpPost("ExportExcel")]
        public async Task<IActionResult> ExportExcel([FromBody] vmFTTHOTCTSel vm)
        {
            var fileBytes = await _IOTCTselCreateReconService.ExportExcel(vm);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTCHCXL CreatePO.xlsx");
        }

        [HttpGet("DownloadTemplate")]
        public async Task<IActionResult> DownloadTemplate()
        {
            var fileBytes = await _IOTCTselCreateReconService.DownloadTemplate();

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTCHCXL_Template.xlsx");
        }

        [HttpPost("ParseOTCTselExcel")]
        public async Task<IActionResult> ParseOTCTselExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is required");

            var result = await _IOTCTselCreateReconService.ParseOTCTselExcel(file);
            return Ok(result);
        }

        [HttpPost("SubmitOTCTsel")]
        public async Task<IActionResult> SubmitOTCTsel([FromBody] vmFTTHOTCTselSubmit vm)
        {
                var result = await _IOTCTselCreateReconService.SubmitOTCTsel(vm);
                return Ok(result);
        }
    }
}