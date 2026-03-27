using ARSystem.API.Finance.Middleware;
using ARSystem.Application.DTOs.FIN.PrintInvoice;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.PrintInvoice;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.PrintInvoice
{
    [Area("ARD")]
    [SubArea("PrintInvoice")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class CNInvoiceController(IPrintInvoiceSubmitService IPrintInvoiceSubmitService, ItrxInvoiceService invoiceService) : ControllerBase
    {
        private readonly IPrintInvoiceSubmitService _IPrintInvoiceSubmitService = IPrintInvoiceSubmitService;
        private readonly ItrxInvoiceService _invoiceService = invoiceService;

        [HttpPost("")]
        public async Task<IActionResult> CNInvoice(trxPrintInvoiceDto data)
        {
            var result = await _IPrintInvoiceSubmitService.CNInvoice(data);
            var invoiceIds = result.Select(x => x.trxInvoiceID).ToList();
            var invoices = await _invoiceService.GetListAsync(x => invoiceIds.Contains(x.ID));
            var invoiceNumberList = invoices.Select(x => x.InvoiceNumber).ToList();
            var count = invoiceNumberList.Count;

            string message;
            if (count == 1)
            {
                message = $"Invoice ({invoiceNumberList[0]}) has been CN and the status<br>" +
                         $"has been updated to <em>CN from Print Invoice</em>.<br>" +
                         $"The invoice can now be reposted.";
            }
            else if (count <= 5)
            {
                var invoiceNumbers = string.Join(", ", invoiceNumberList);
                message = $"Invoices ({invoiceNumbers}) have been CN and the status<br>" +
                         $"has been updated to <em>CN from Print Invoice</em>.<br>" +
                         $"The invoices can now be reposted.";
            }
            else
            {
                var displayNumbers = string.Join(", ", invoiceNumberList.Take(5));
                var remaining = count - 5;
                message = $"Invoices ({displayNumbers} and {remaining} more) have been CN and the status<br>" +
                         $"has been updated to <em>CN from Print Invoice</em>.<br>" +
                         $"The invoices can now be reposted.";
            }

            return Ok(result).WithMessage(HttpContext, message);
        }
    }
}
