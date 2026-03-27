using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.PrintInvoice;
using ARSystem.Domain.Models.ViewModels.FIN.PrintInvoice;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.PrintInvoice
{
    [Area("ARD")]
    [SubArea("PrintInvoice")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController(IPrintInvoiceGridService _gridService) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> Grid(vmPrintInvoiceGrid filter)
        {
            return Ok(await _gridService.GetGrid(filter).ConfigureAwait(false));
        }
    }
}
