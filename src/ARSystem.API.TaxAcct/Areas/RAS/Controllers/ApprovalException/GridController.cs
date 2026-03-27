using System.Text;
using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Modules.RAS.ApprovalException;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.SONumbException
{
    [Area("RAS")]
    [SubArea("ApprovalException")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController(IApprovalExceptionGridService _gridService) : ControllerBase
    {
        [HttpGet("parameter")]
        public async Task<IActionResult> Grid(string? Status, string? StartPeriod, string? EndPeriod)
        {
            string? status = !string.IsNullOrEmpty(Status)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(Status))
                : null;

            var startPeriod = !string.IsNullOrEmpty(StartPeriod)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(StartPeriod))
                : null;

            var endPeriod = !string.IsNullOrEmpty(EndPeriod)
                ? Encoding.UTF8.GetString(Convert.FromBase64String(EndPeriod))
                : null;

            return Ok(await _gridService.GetList(status, startPeriod, endPeriod).ConfigureAwait(false));
        }

    }
}
