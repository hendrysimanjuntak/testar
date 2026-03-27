using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.CreateInvoice;
using ARSystem.Domain.Models.ViewModels.FIN.CreateInvoice;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.CreateInvoice
{
    [Area("ARD")]
    [SubArea("CreateInvoice")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController(ICreateInvoiceGridService _gridService) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> GetGridListSONumber(vmCreateInvoiceGrid filter)
        {
            return Ok(await _gridService.GetListSONumber(filter).ConfigureAwait(false));
        }
    }
}
