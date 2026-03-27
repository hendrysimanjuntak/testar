using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ARProcess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.ARProcess
{
    [Area("ARR")]
    [SubArea("ARProcess")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly IARProcessDocumentService _documentService;

        public DocumentController(IARProcessDocumentService ARProcessDocumentService)
        {
            _documentService = ARProcessDocumentService;
        }
        [HttpGet("GetDocumentReceipt")]
        public async Task<IActionResult> GetDocumentReceipt(long InvoiceID)
        {
            return Ok(await _documentService.GetDocument(InvoiceID));
        }
    }
}
