using ARSystem.Application.Interfaces.Modules.FIN.ARD.ChecklistInvoice;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.SubmitOperator;
using ARSystem.Domain.Models.Datatables.FIN.ChecklistInvoice;
using ARSystem.Domain.Models.Datatables.FIN.SubmitOperator;
using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.Web.Areas.Finance.Controllers.ARR.SubmitOperator
{
    [Area("Finance")]
    [SubArea("ARR")]
    public class SubmitOperatorController : Controller
    {
        private readonly ISubmitOperatorExcelService _excelService;
        public SubmitOperatorController(ISubmitOperatorExcelService submitOperatorExcelService)
        {
            _excelService = submitOperatorExcelService;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Areas/Finance/Views/ARR/SubmitOperator/Index.cshtml");
        }

        //[HttpGet("SubmitedInvoice")]
        //public IActionResult SubmitedInvoice()
        //{
        //    return View("~/Areas/Finance/Views/ARR/SubmitOperator/SubmitedInvoice.cshtml");
        //}

        [HttpGet("ExportExcelSubmitOperator")]
        public async Task<IActionResult> ExportExcelCheclistInvoice([FromQuery] dtSubmitOperator filter)
        {
            try
            {
                var stream = await _excelService.ExportExcelSubmitOperator(filter);
                return File(stream,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            $"SubmitOperator{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
    }
}
