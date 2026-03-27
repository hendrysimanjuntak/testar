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
    public class DetailStatusController : ControllerBase
    {
        private readonly IDetailStatusChecklistInvoiceService _detailStatusService;

        public DetailStatusController(IDetailStatusChecklistInvoiceService detailStatusChecklistInvoiceService)
        {
            _detailStatusService = detailStatusChecklistInvoiceService;
        }

        [HttpGet]
        public async Task<IActionResult> GetStatusDetails([FromQuery] int CurrentStatusID, string CustomerID)
        {
            var result = await _detailStatusService.GetDetailStatus(CurrentStatusID, CustomerID);
            return Ok(result);
        }
    }
}
