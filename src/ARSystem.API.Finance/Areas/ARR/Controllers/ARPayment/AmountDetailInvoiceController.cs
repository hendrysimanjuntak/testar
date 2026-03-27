using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.ARPayment
{
    [Area("ARR")]
    [SubArea("ARPayment")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class AmountDetailInvoiceController : ControllerBase
    {
        private readonly IvwARPaymentAmountDetailInvoiceService _vwARPaymentAmountDetailInvoiceService;

        public AmountDetailInvoiceController(IvwARPaymentAmountDetailInvoiceService ivwARPaymentAmountDetailInvoiceService)
        {
            _vwARPaymentAmountDetailInvoiceService = ivwARPaymentAmountDetailInvoiceService;
        }

        [HttpGet("GetAmountDetailInvoice")]
        public async Task<IActionResult> GetAmountDetailInvoice(long invoiceID)
        {
            var result = await _vwARPaymentAmountDetailInvoiceService.GetByPKAsync(invoiceID);
            return Ok(result);
        }
    }
}
