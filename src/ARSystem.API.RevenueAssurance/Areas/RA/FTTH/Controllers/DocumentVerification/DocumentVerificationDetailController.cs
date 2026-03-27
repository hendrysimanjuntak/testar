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
    public class DocumentVerificationDetailController : ControllerBase
    {
        private readonly IDocumentVerificationDetailService _IDocumentVerificationDetailService;

        public DocumentVerificationDetailController(IDocumentVerificationDetailService IDocumentVerificationDetailService)
        {
            _IDocumentVerificationDetailService = IDocumentVerificationDetailService;
        }

        [HttpPost("LogApproval")]
        public async Task<IActionResult> LogApproval([FromBody] vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification)
        {
            var result = await _IDocumentVerificationDetailService.LogApproval(vmFTTHDashboardSummaryDocumentVerification);
            return Ok(result);
        }

        [HttpPost("LogDocument")]
        public async Task<IActionResult> LogDocument([FromBody] vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification)
        {
            var result = await _IDocumentVerificationDetailService.LogDocument(vmFTTHDashboardSummaryDocumentVerification);
            return Ok(result);
        }


        [HttpPost("SubmitDetail")]
        public async Task<IActionResult> SubmitDetail([FromBody] vmSubmitDocumentVerificationRequest vmSubmitDocumentVerificationRequest)
        {
            var result = await _IDocumentVerificationDetailService.SubmitDetail(vmSubmitDocumentVerificationRequest);
            return Ok(result);
        }

        [HttpPost("ExportDetailExcel")]
        public async Task<IActionResult> ExportDetailExcel([FromBody] vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification)
        {
            var fileBytes = await _IDocumentVerificationDetailService.ExportDetailExcel(vmFTTHDashboardSummaryDocumentVerification);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Detail Document Verification.xlsx");
        }

        [HttpPost("ExportLogExcel")]
        public async Task<IActionResult> ExportLogExcel([FromBody] vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification)
        {
            var fileBytes = await _IDocumentVerificationDetailService.ExportLogExcel(vmFTTHDashboardSummaryDocumentVerification);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Detail Log Document Verification.xlsx");
        }

        [HttpPost("ExportDocumentExcel")]
        public async Task<IActionResult> ExportDocumentExcel([FromBody] vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification)
        {
            var fileBytes = await _IDocumentVerificationDetailService.ExportDocumentExcel(vmFTTHDashboardSummaryDocumentVerification);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Summary Document Verification.xlsx");
        }
    }
}
