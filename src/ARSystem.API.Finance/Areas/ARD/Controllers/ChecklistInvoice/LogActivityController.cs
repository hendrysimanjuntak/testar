using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.ChecklistInvoice;
using ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.ChecklistInvoice
{
    [Area("ARD")]
    [SubArea("ChecklistInvoice")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class LogActivityController : ControllerBase
    {
        private readonly ILogActivityHistoryChecklistInvoiceService _logActivityHistoryChecklistInvoiceService;
        public LogActivityController(ILogActivityHistoryChecklistInvoiceService logActivityService)
        {
            _logActivityHistoryChecklistInvoiceService = logActivityService;
        }
        [HttpGet]
        public async Task<IActionResult> GetLogHistory(long trxInvoiceHeaderID)
        {
            var response = await _logActivityHistoryChecklistInvoiceService.GetLogActivityHistory(trxInvoiceHeaderID);
            return Ok(response);
        }
    }
}
