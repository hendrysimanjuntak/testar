using ARSystem.API.Finance.Middleware;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Http;

using ARSystem.Domain.Models.ViewModels.BADownTime;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Application.Interfaces.Modules.FIN.Dashboard.BADownTime;


namespace ARSystem.API.Master.Controllers.Finance.Areas.ARD.Controllers.BADownTime
{
    [Area("ARD")]
    [SubArea("BADownTime")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class BADownTimeRequestController(IBADownTimeRequestService _requestService) : ControllerBase

    {
        [HttpPost("Create")]
        //public async Task<IActionResult> CreateAsync([FromBody] vmBADownTime dataPost)
            public async Task<IActionResult> CreateAsync([FromForm] vmBADownTime dataPost)
        {
            var result = await _requestService.Create(dataPost);
            //return Ok(result).WithMessage(HttpContext, "Data has been created");
            return Ok(result).WithMessage(HttpContext, $"Data has been saved with request number : {result.RequestNumber}");
        }

        [HttpPut("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] vmBADownTime dataPost)
        {
            var result = await _requestService.Update(dataPost);
            return Ok(result).WithMessage(HttpContext, "Data has been updated");
        }

        [HttpPut("Approval")]
        public async Task<IActionResult> UpdateAsync2(vmApprovalBADT dataPost)
        {
            var result = await _requestService.Approval(dataPost);
            return Ok(result).WithMessage(HttpContext, "Data has been updated");
        }
    }

}
