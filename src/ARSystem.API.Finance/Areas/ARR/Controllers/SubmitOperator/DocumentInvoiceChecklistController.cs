using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.SubmitOperator;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.SubmitOperator
{
    [Area("ARR")]
    [SubArea("SubmitOperator")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DocumentInvoiceChecklistController : ControllerBase
    {
        private readonly IDocumentInvoiceChecklistService _documentInvoiceChecklistService;

        public DocumentInvoiceChecklistController(IDocumentInvoiceChecklistService DocumentInvoiceChecklistService)
        {
            _documentInvoiceChecklistService = DocumentInvoiceChecklistService;
        }

        [HttpGet]
        public async Task<IActionResult> GetByInvoiceNumber([FromQuery] long trxInvoiceID)
        {
            var result = await _documentInvoiceChecklistService.GetDocumentInvoiceChecklist(trxInvoiceID);
            return Ok(result);
        }
    }
}
