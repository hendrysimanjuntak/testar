using ARSystem.API.Finance.Middleware;
using Microsoft.AspNetCore.Mvc;
using ARSystem.Domain.Models.ViewModels.PenaltyKeterlambatan;
using ARSystem.Application.Interfaces.Modules.FIN.Dashboard.Penalty;

namespace ARSystem.API.Master.Controllers.Finance.Areas.ARR.Controllers.PenaltyKeterlambatan
{
    [Area("ARD")]
    [SubArea("PenaltyKeterlambatan")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class PenaltyKeterlambatanRequestController(IPenaltyKeterlambatanRequestService _requestService) : ControllerBase

    {
        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromForm] vmPenaltyKeterlambatan dataPost)
        {
            var result = await _requestService.Create(dataPost);
            //return Ok(result).WithMessage(HttpContext, $"Data has been saved with request number");
            return Ok(result).WithMessage(HttpContext, $"Data has been saved");
        }

        [HttpPut("Update")]
        public async Task<IActionResult> UpdateAsync([FromForm] vmPenaltyKeterlambatan dataPost)
        {
            var result = await _requestService.Update(dataPost);
            return Ok(result).WithMessage(HttpContext, "Data has been updated");
        }
    }

}
