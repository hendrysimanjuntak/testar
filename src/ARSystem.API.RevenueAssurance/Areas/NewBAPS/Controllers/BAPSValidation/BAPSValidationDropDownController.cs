using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidation;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.BAPSValidation
{
    [Area("NewBAPS")]
    [SubArea("BapsValidation")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class BAPSValidationDropDownController : ControllerBase
    {
        private readonly IBAPSValidationDropdownService _bapsValidationDropdownService;
        public BAPSValidationDropDownController(IBAPSValidationDropdownService bapsValidationDropdownService)
        {
            _bapsValidationDropdownService = bapsValidationDropdownService;
        }

        //[HttpGet("GetDdlSiroBySONumber/{SONumber}")]
        //public async Task<IActionResult> GetDdlSiroBySONumber(string SONumber)
        //{
        //    return Ok(await _bapsValidationDropdownService.GetDdlSiro(SONumber));
        //}

        //[HttpGet("GetDdlBAPSType")]
        //public async Task<IActionResult> GetDdlBAPSType()
        //{
        //    return Ok(await _bapsValidationDropdownService.GetDdlBAPSType());
        //}

        //[HttpGet("GetDdlPowerType")]
        //public async Task<IActionResult> GetDdlPowerType()
        //{
        //    return Ok(await _bapsValidationDropdownService.GetDdlPowerType());
        //}

        //[HttpGet("GetDdlInvoiceType")]
        //public async Task<IActionResult> GetDdlInvoiceType()
        //{
        //    return Ok(await _bapsValidationDropdownService.GetDdlInvoiceType());
        //}

        [HttpGet("GetDdlStatusCreateBAPS")]
        public async Task<IActionResult> GetDdlStatusCreateBAPS()
        {
            return Ok(await _bapsValidationDropdownService.GetDdlStatusCreateBAPS());
        }
    }
}
