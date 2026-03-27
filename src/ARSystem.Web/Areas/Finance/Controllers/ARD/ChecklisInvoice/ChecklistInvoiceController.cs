using ARSystem.Application.Interfaces.Modules.FIN.ARD.ChecklistInvoice;
using ARSystem.Domain.Models.Datatables.FIN.ChecklistInvoice;
using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.Web.Areas.Finance.Controllers.ARD.ChecklisInvoice
{
    [Area("Finance")]
    [SubArea("ARD")]
    public class ChecklistInvoiceController : Controller
    {
        private readonly IChecklistInvoiceExcelService _excelService;
        public ChecklistInvoiceController(IChecklistInvoiceExcelService checklistInvoiceExcelService)
        {
            _excelService = checklistInvoiceExcelService;
        }
        public IActionResult Index()
        {
            return View("~/Areas/Finance/Views/ARD/ChecklistInvoice/Index.cshtml");
        }

        [HttpGet("ExportExcelCheclistInvoice")]
        public async Task<IActionResult> ExportExcelCheclistInvoice([FromQuery] dtChecklistInvoice filter)
        {
            try
            {
                var stream = await _excelService.ExportExcelCheclistInvoice(filter);
                return File(stream,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            $"ChecklistInvoice_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
    }
}
