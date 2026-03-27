using ARSystem.API.Master.Middleware;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.Pkcs;

namespace ARSystem.API.Master.Controllers.FIN.StopAccrue.ReactiveStopAccrue
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReactiveStopAccrueRequestController(IReactiveStopAccrueRequestService IReactiveStopAccrueService) : ControllerBase
    {
        private readonly IReactiveStopAccrueRequestService _reactivestopAccrueService = IReactiveStopAccrueService;

        //[HttpPost("SaveAsDraft")]
        //public async Task<IActionResult> SaveAsDraft([FromBody] vmStopAccrue data)
        //{
        //    data.StatusID = 1;
        //    var result = await _reactivestopAccrueService.SubmitRequest(data);
        //    return Ok(result).WithMessage(HttpContext, $"Data has been successfully saved as Draft with request number : {result.RequestNumber}");
        //}

        [HttpPost("SubmitRequest")]
        public async Task<IActionResult> SubmitRequest([FromBody] vmReactiveStopAccrue data)
        {
            var result = await _reactivestopAccrueService.SubmitRequest(data);
            return Ok(result).WithMessage(HttpContext, $"Data has been successfully saved with request number : {result.RequestNumber}");
        }

        [HttpPost("UpdateRequest")]
        public async Task<IActionResult> UpdateRequest([FromBody] vmReactiveStopAccrue data)
        {
            var result = await _reactivestopAccrueService.SubmitRequest(data);
            return Ok(result).WithMessage(HttpContext, $"Data has been succesfully updated");
        }
    }
}
