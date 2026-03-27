using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Interfaces;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Master.Controllers.FIN.StopAccrue.ReactiveStopAccrue
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReactiveStopAccrueController(IReactiveStopAccrueService _IReactiveStopAccrueService) : ControllerBase
    {
        [HttpGet("List")]
        public IActionResult GetList([FromQuery] List<string> listSONumb)

        {
            return Ok(_IReactiveStopAccrueService.GetList(listSONumb));

        }
    }
}
