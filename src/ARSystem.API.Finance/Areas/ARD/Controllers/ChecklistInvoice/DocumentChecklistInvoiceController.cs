using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.ChecklistInvoice;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.ChecklistInvoice
{
    [Area("ARD")]
    [SubArea("ChecklistInvoice")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DocumentChecklistInvoiceController : ControllerBase
    {
        private readonly IDocumentChecklistInvoiceService _documentChecklistInvoiceService;

        public DocumentChecklistInvoiceController(IDocumentChecklistInvoiceService documentChecklistInvoiceService)
        {
            _documentChecklistInvoiceService = documentChecklistInvoiceService;
        }

        [HttpGet]
        public async Task<IActionResult> GetDocumentChecklist([FromQuery] string CustomerID)
        {
            var result = await _documentChecklistInvoiceService.GetDocumentChecklistInvoice(CustomerID);
            return Ok(result);
        }

        [HttpGet("GetDocumentChecklistHistory")] 
        public async Task<IActionResult> GetDocumentChecklistHistory([FromQuery] long trxInvoiceHeaderID)
        {
            var result = await _documentChecklistInvoiceService.GetDocumentChecklistHistory(trxInvoiceHeaderID);
            return Ok(result);
        }
    }
}
