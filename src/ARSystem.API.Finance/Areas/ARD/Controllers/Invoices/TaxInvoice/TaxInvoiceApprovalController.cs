using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.Invoices.TaxInvoice;
using ARSystem.Domain.Interfaces;
using ARSystem.Domain.Models.ViewModels;
using ARSystem.Domain.Models.ViewModels.Invoices.TaxInvoice;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.Invoices
{
    [Area("ARD")]
    [SubArea("Invoices")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class TaxInvoiceApprovalController(ITaxInvoiceApprovalService _ITaxInvoiceApprovalService) : ControllerBase
    {
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] vmTaxInvoiceEdit param)
        {
            try
            {
                var result = await Task.Run(() => _ITaxInvoiceApprovalService.Update(param));

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    isValid = false,
                    message = "Failed to Update data.",
                    error = ex.Message
                });
            }
        }

    }
}
