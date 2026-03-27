using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.CheckingDocument;
using ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.CheckingDocument;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS;
using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Data;
using System.Linq.Expressions;
using System.Text;


namespace ARSystem.Web.Areas.RevenueAssurance.Controllers.NewBAPS.CheckingDocument
{
    [Area("RevenueAssurance")]
    [SubArea("NewBAPS")]
    public class CheckingDocumentController : Controller
    {
        private readonly ICheckingDocumentExcelService _checkingDocumentExcelService;
        public CheckingDocumentController(IOptions<ApiModulesSettings> options, ICheckingDocumentExcelService checkingDocumentExcelService)
        {
            _checkingDocumentExcelService = checkingDocumentExcelService;
        }

        public IActionResult Index()
        {
            return View("~/Areas/RevenueAssurance/Views/NewBAPS/CheckingDocument/Index.cshtml");
        }

        [HttpGet("ExportExcelCheckingDocument")]
        public async Task<IActionResult> ExportExcelCheckingDocument([FromQuery] dtGridFilterRequest filter)
        {
            try
            {
                var stream = await _checkingDocumentExcelService.ExportExcelAsync(filter);
                return File(stream,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            $"CheckingDocument_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
    }
}
