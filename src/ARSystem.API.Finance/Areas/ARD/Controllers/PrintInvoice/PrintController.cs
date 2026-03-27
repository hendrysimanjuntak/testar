using ARSystem.API.Finance.Middleware;
using ARSystem.Application.DTOs.FIN.PrintInvoice;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.PrintInvoice;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.PrintInvoice
{
    [Area("ARD")]
    [SubArea("PrintInvoice")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class PrintController(IPrintInvoiceSubmitService IPrintInvoiceSubmitService) : ControllerBase
    {
        private readonly IPrintInvoiceSubmitService _IPrintInvoiceSubmitService = IPrintInvoiceSubmitService;

        [HttpPost("")]
        public async Task<IActionResult> PrintInvoice(trxPrintInvoiceDto data)
        {
            var result = await _IPrintInvoiceSubmitService.PrintInvoice(data);
            return Ok(result).WithMessage(HttpContext, $"{data.ID.Count} Invoice been printed.");
        }
    }
}
