using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.DocumentVerification;
using ARSystem.Domain.Models.ViewModels.FTTH.DocumentVerification;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.RevenueAssurance.Areas.RA.FTTH.Controllers.DocumentVerification
{
    [ApiController]
    [Area("RA")]
    [SubArea("FTTH")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DocumentVerificationController : ControllerBase
    {
        private readonly IDocumentVerificationService _IDocumentVerificationService;

        public DocumentVerificationController(IDocumentVerificationService IDocumentVerificationService)
        {
            _IDocumentVerificationService = IDocumentVerificationService;
        }

        [HttpPost("Summary")]
        public async Task<IActionResult> Summary([FromBody] vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification)
        {
                var result = await _IDocumentVerificationService.Summary(vmFTTHDashboardSummaryDocumentVerification);
                return Ok(result);
        }

        [HttpPost("ApproveReject")]
        public async Task<IActionResult> ApproveReject([FromBody] vmFTTHDocumentVerificationStatus vmFTTHDocumentVerificationStatus)
        {
            var result = await _IDocumentVerificationService.ApproveReject(vmFTTHDocumentVerificationStatus);
            return Ok(result);
        }


        [HttpPost("ExportExcel")]
        public async Task<IActionResult> ExportExcel([FromBody] vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification)
        {
                var fileBytes = await _IDocumentVerificationService.ExportSummaryExcel(vmFTTHDashboardSummaryDocumentVerification);
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Summary Document Verification.xlsx");
        }

        [HttpPost("ValidateExcel")]
        public async Task<IActionResult> ValidateExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is required");

                var result = await _IDocumentVerificationService.ParseSoNumberExcel(file);
                return Ok(result);
        }
    }
}