using ARSystem.API.Finance.Middleware;
using ARSystem.Application.DTOs.FIN.CreateInvoice;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.CreateInvoice;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.CreateInvoice
{
    [Area("ARD")]
    [SubArea("CreateInvoice")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class SubmitController(ICreateInvoiceSubmitService ICreateInvoiceSubmitService) : ControllerBase
    {
        private readonly ICreateInvoiceSubmitService _invoiceService = ICreateInvoiceSubmitService;

        [HttpPost("")]
        public async Task<IActionResult> Submit(trxInvoiceDto data)
        {
            var result = await _invoiceService.Submit(data);
            if(data.IsReject == false)
            {
                return Ok(result).WithMessage(HttpContext, $"Create Invoice with invoice number ({data.InvoiceNumber}) has been submitted.");
            }
            else
            {
                return Ok(result).WithMessage(HttpContext, $"({data.listSONumber.Count()}) SONumber has been rejected successfully");
            }
        }
    }
}
