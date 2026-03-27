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
    public class ReconcileTelkomCreateReconController : ControllerBase
    {
        private readonly IReconcileTelkomCreateReconService _IReconcileTelkomCreateReconService;

        public ReconcileTelkomCreateReconController(IReconcileTelkomCreateReconService IReconcileTelkomCreateReconService)
        {
            _IReconcileTelkomCreateReconService = IReconcileTelkomCreateReconService;
        }

        [HttpPost("PreviewRecon")]
        public async Task<IActionResult> PreviewRecon([FromBody] List<vmFTTHReconTelkomPreview> parsedData)
        {
            var result = await _IReconcileTelkomCreateReconService.PreviewRecon(parsedData);
            return Ok(result);
        }

        [HttpPost("ExportExcel")]
        public async Task<IActionResult> ExportExcel([FromBody] List<vmFTTHReconTelkomPreview> parsedData)
        {
            var fileBytes = await _IReconcileTelkomCreateReconService.ExportExcel(parsedData);

            return File(
                fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Recon_Preview.xlsx"
            );
        }

        [HttpGet("DownloadTemplate")]
        public async Task<IActionResult> DownloadTemplate()
        {
            var fileBytes = await _IReconcileTelkomCreateReconService.DownloadTemplate();

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTCHCXL_Template.xlsx");
        }

        [HttpPost("UploadSONumber")]
        public async Task<IActionResult> UploadSONumber(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is required");

            var result = await _IReconcileTelkomCreateReconService.ParseReconExcel(file);
            return Ok(result);
        }

        [HttpPost("SubmitRecon")]
        public async Task<IActionResult> SubmitPO([FromForm] vmFTTHReconTelkomSubmit data)
        {
            var result = await _IReconcileTelkomCreateReconService.SubmitRecon(data);
            return Ok(result).WithMessage(HttpContext, $"{data.Header.SubmissionType} Document Number {data.Header.DocumentNumber} successfully submitted to Finance.");
        }

        [HttpPost("UpdateRecon")]
        public async Task<IActionResult> UpdateRecon([FromForm] vmFTTHReconTelkomSubmit data)
        {
            var result = await _IReconcileTelkomCreateReconService.UpdateRecon(data);
            return Ok(result).WithMessage(HttpContext, $"{data.Header.SubmissionType} Document Number {data.Header.DocumentNumber} successfully submitted to Finance.");
        }
    }
}