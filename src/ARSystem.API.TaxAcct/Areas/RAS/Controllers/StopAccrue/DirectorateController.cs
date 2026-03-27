using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.StopAccrue
{
    [Area("RAS")]
    [SubArea("StopAccrue")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DirectorateController(IStopAccrueDirectorateService DirectorateService) : ControllerBase
    {
        public static class ActionTokens
        {
            public const string Directorate = "5ce8da0b-5240-4fe5-a621-7e2b99d6da11";
        }

        [HttpGet]
        public IActionResult Directorate()
        {
            return Ok(DirectorateService.GetList());
        }
    }
}
