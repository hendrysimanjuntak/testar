using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Interfaces;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.StopAccrue
{
    [Area("RAS")]
    [SubArea("StopAccrue")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class SiteController(IStopAccrueSiteService IStopAccrueSiteService) : ControllerBase
    {
        [HttpGet("List")]
        public IActionResult GetList([FromQuery] List<string> listSONumb)
        {
            var (Data, TotalCount, FilterCount) = IStopAccrueSiteService.GetSiteList(listSONumb);
            var reponse = new
            {
                Data,
                TotalCount,
                FilterCount
            };
            return Ok(reponse);
        }

        [HttpPost("Grid")]
        public async Task<IActionResult> Grid([FromBody] IParamSearch paramSearch)
        {
            return Ok(await IStopAccrueSiteService.GetGrid(paramSearch));
        }

        [HttpGet("GetGrid")]
        public IActionResult GetGrid([FromQuery] int Draw, [FromQuery] string SearchTerm, [FromQuery] int? PageNumber, [FromQuery] int? PageSize)
        {
            var result = IStopAccrueSiteService.GetGridCustom(SearchTerm, PageNumber, PageSize);
            result.Draw = Draw;
            return Ok(result);
        }

        [HttpGet("GetList")]
        public IActionResult GetList([FromQuery] string? CompanyID, [FromQuery] string? OperatorID, [FromQuery] int? Year)
        {
            var result = IStopAccrueSiteService.GetListAsync(CompanyID, OperatorID, Year);
            return Ok(result);
        }

        [HttpGet("GetGridCustom")]
        public IActionResult GetGridCustom([FromQuery] string? CompanyID, [FromQuery] string? OperatorID, [FromQuery] int? Year)
        {
            var result = IStopAccrueSiteService.GetListCustom(CompanyID, OperatorID, Year);
            return Ok(result);
        }
    }
}
