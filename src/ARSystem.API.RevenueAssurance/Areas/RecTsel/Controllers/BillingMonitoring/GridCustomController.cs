using ARSystem.API.RevenueAssurance.Middleware;
using Microsoft.AspNetCore.Mvc;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.BillingMonitoring;
using Microsoft.Extensions.Options;

using ARSystem.Domain.Interfaces;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.RecTsel.BillingMonitoring;


namespace ARSystem.API.RevenueAssurance.Areas.RecTsel.Controllers.BillingMonitoring
{
    [Area("RecTsel")]
    [SubArea("BillingMonitoring")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridCustomController(IGridCustomService _IGridCustomService) : ControllerBase
    {
        [HttpPost]
        public IActionResult GetGridCustom([FromBody] dtBillingMonitoring filter) // [FromQuery] int Draw, [FromQuery] string SearchTerm, [FromQuery] int? PageNumber, [FromQuery] int? PageSize)
        {
            var result = _IGridCustomService.GetGridCustom(filter); // SearchTerm, PageNumber, PageSize)
            result.Draw = filter.Draw;
            return Ok(result);
        }
    }
}
