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
    public class OTCHCXLCreatePOController : ControllerBase
    {
        private readonly IOTCHCXLCreatePOService _IOTCHCXLCreatePOService;

        public OTCHCXLCreatePOController(IOTCHCXLCreatePOService IOTCHCXLCreatePOService)
        {
            _IOTCHCXLCreatePOService = IOTCHCXLCreatePOService;
        }

        [HttpPost("ValidatePO")]
        public async Task<IActionResult> Summary([FromBody] vmFTTHOTCHXCL vmFTTHOTCHXCL)
        {
            var result = await _IOTCHCXLCreatePOService.ValidatePO(vmFTTHOTCHXCL);
            return Ok(result);
        }

        [HttpPost("ExportExcel")]
        public async Task<IActionResult> ExportExcel([FromBody] vmFTTHOTCHXCL vmFTTHOTCHXCL)
        {
            var fileBytes = await _IOTCHCXLCreatePOService.ExportExcel(vmFTTHOTCHXCL);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTCHCXL CreatePO.xlsx");
        }

        [HttpGet("DownloadTemplate")]
        public async Task<IActionResult> DownloadTemplate()
        {
            var fileBytes = await _IOTCHCXLCreatePOService.DownloadTemplate();

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTCHCXL_Template.xlsx");
        }

        [HttpPost("UploadHomepass")]
        public async Task<IActionResult> UploadHomepass(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is required");

            var result = await _IOTCHCXLCreatePOService.ParseHomepassExcel(file);
            return Ok(result);
        }

        [HttpPost("SubmitPO")]
        public async Task<IActionResult> SubmitPO([FromForm] vmFTTHOTCHCXLSubmit vmFTTHOTCHCXLSubmit)
        {
            var result = await _IOTCHCXLCreatePOService.SubmitPO(vmFTTHOTCHCXLSubmit);
            return Ok(result).WithMessage(HttpContext, $"PO Number {vmFTTHOTCHCXLSubmit.Header.PONumber} successfully created");
        }
    }
}
