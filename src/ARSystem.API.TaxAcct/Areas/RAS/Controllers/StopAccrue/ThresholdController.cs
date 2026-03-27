using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.StopAccrue
{
    [Area("RAS")]
    [SubArea("StopAccrue")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ThresholdController(IStopAccrueThresholdService _thresholdService) : ControllerBase
    {
        public static class ActionTokens
        {
            public const string UserDirectorate = "c91a3f83-9f3e-496c-a999-50a2d72ee8fb";
            public const string Create = "a3f50895-3d73-4449-949b-b655eb9913c2";
            public const string Update = "f9e48d83-339e-4d7a-b5fd-80cb99dd9a31";
        }

        [HttpGet("UserDirectorate")]
        public async Task<IActionResult> GetByUserDirectorate()
        {
            return Ok(await _thresholdService.GetByUserDirectorate());
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync(mstStopAccrueThreshold dataPost)
        {
            var result = await _thresholdService.Create(dataPost);
            return Ok(result).WithMessage(HttpContext, $"Threshold ID {result.ID} has been created");
        }

        [HttpPut("Update")]
        public async Task<IActionResult> UpdateAsync(mstStopAccrueThreshold dataPost)
        {
            var result = await _thresholdService.Update(dataPost);
            return Ok(result).WithMessage(HttpContext, $"Threshold ID {result.ID} has been updated");
        }
    }
}
