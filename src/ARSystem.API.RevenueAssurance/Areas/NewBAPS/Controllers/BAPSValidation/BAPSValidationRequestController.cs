using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidation;
using ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.BAPSValidation;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.BAPSValidation;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.BAPSValidation
{
    [Area("NewBAPS")]
    [SubArea("BapsValidation")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class BAPSValidationRequestController(IBAPSValidationRequestService _service) : ControllerBase
    {
        [HttpPost("CreateBAPS")]
        public async Task<IActionResult> CreateBAPS([FromForm] vmBAPSValidationRequest post)
        {
            var result = await _service.Create(post);
            return Ok(result);
        }

        [HttpPost("UpdateBAPS")]
        public async Task<IActionResult> UpdateBAPS([FromForm] vmBAPSValidationRequest post)
        {
            var result = await _service.Update(post);
            return Ok(result);
        }

        [HttpPost("UpdateDetailDistanceCommercial")]
        public async Task<IActionResult> UpdateDetailDistanceCommercial([FromBody] vmFODistanceCommercial post)
        {
            var result = await _service.UpdateDetailDistanceCommercial(post);
            return Ok(result);
        }

    }
}
