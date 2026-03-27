using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.Invoices.TaxInvoice;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.RecTsel.BillingMonitoring;
using ARSystem.Application.Services.Modules.RevenueAssurance.RecTsel.BillingMonitoring;
using ARSystem.Domain.Models.Datatables.FIN.Invoices.TaxInvoice;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.BillingMonitoring;
using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Options;
using System.Collections.Specialized;
using System.Data;
using System.Linq.Expressions;
using System.Web;


namespace ARSystem.Web.Areas.Finance.Controllers.ARD.Invoices.TaxInvoice
{
    [Area("Finance")]
    [SubArea("ARD")]
    public class TaxInvoiceEditApprovalController : Controller
    {
        private readonly ITaxInvoiceApprovalExcelService _gridApprovalExcelService;

        public static class ActionTokens
        {
            public const string Index = "ba0aaba2-b01f-46ae-a4e3-e55a6d14a547";
        }

        public TaxInvoiceEditApprovalController(IOptions<ApiModulesSettings> options,
            ITaxInvoiceApprovalExcelService gridApprovalExcelService)
        {
            _gridApprovalExcelService = gridApprovalExcelService;
        }

        public IActionResult Index()
        {
            return View("~/Areas/Finance/Views/ARD/Invoices/TaxInvoice/IndexApproval.cshtml");
        }

        [HttpGet("Grid/ExportExcel")]
        public async Task<IActionResult> ExportExcelGrid()
        {
            var param = HttpContext.Request.Query["params"].ToString();
            var filter = Newtonsoft.Json.JsonConvert.DeserializeObject<dtTaxInvoice>(Common.DecodeBTOA(param));

            try
            {
                var stream = await _gridApprovalExcelService.ExportExcelAsync(filter);
                return File(stream,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            $"TaxInvoiceApproval_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
    }
}
