using System.Data;
using System.Globalization;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.PrintInvoice;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FIN.PrintInvoice;
using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ARSystem.Web.Areas.Finance.Controllers.ARD
{
    [Area("Finance")]
    [SubArea("ARD")]
    public class PrintInvoiceController : Controller
    {
        private readonly ApiModulesSettings _settings;
        private readonly PdfHelper _pdfHelper;
        private readonly IPrintInvoiceGridService _gridService;
        private readonly IServiceProvider _serviceProvider;
        public static class ActionTokens
        {
            public const string Index = "496d4124-551d-4c4b-bd36-39c6ebb969f8";
        }
        public PrintInvoiceController(
            IOptions<ApiModulesSettings> options,
            PdfHelper pdfHelper,
            IPrintInvoiceGridService gridService,
            IServiceProvider serviceProvider
        )
        {
            _settings = options.Value;
            _pdfHelper = pdfHelper;
            _gridService = gridService;
            _serviceProvider = serviceProvider;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Areas/Finance/Views/ARD/PrintInvoice/Index.cshtml");
        }

        public async Task<IActionResult> Print()
        {
            try
            {
                var param = HttpContext.Request.Query["params"].ToString();
                var filter = Newtonsoft.Json.JsonConvert.DeserializeObject<vmPrintInvoiceGrid>(Common.DecodeBTOA(param));

                if (filter?.ListID == null || !filter.ListID.Any())
                {
                    return BadRequest(new { error = "No invoice selected" });
                }

                var listDataPostedInvoice = await _gridService.GetDataPrintInvoice(filter).ConfigureAwait(false);

                if (!listDataPostedInvoice.Any())
                {
                    return NotFound(new { error = "Invoice data not found" });
                }
                var cultureID = new CultureInfo("id-ID");
                var listDataHTML = listDataPostedInvoice.Select(vw => new vmPrintInvoiceTowerHTMLData
                {
                    trxInvoiceHeaderID = (int)vw.ID,
                    Company = vw.CompanyInvoice,
                    PrintCount = vw.PrintCount,
                    InvNo = vw.InvoiceNumber,
                    InvPrintDate = vw.InvoiceDate.ToString("dd-MMMM-yyyy", cultureID),
                    OperatorDesc = vw.CustomerDesc,
                    Address = vw.Address,
                    Address3 = vw.Address3,
                    Section = vw.Section,
                    Currency = vw.Currency,
                    InvSumADPP = vw.DPPAmount,
                    rawTotalInvoice = vw.TotalAmount,
                    InvTotalDiscount = vw.DiscountAmount,
                    Terbilang = vw.Terbilang,
                    InvTotalAPPN = vw.PPNAmount,
                    InvTotalPenalty = vw.PenaltyAmount,
                    InvTotalAmount = vw.TotalInvoice,
                    IsPPHFinal = vw.IsPPHFinal,
                    BankName = vw.BankName,
                    AccNo = vw.AccountNumber,
                    FullName = vw.SignaturePIC,
                    Position = vw.PositionName,
                    InvSubject = vw.Description,
                    InvAdditionalNote = vw.AdditionalNote,
                    IsPPH = vw.IsPPH,
                    BapsType = vw.BAPSType,
                    ReprintString = vw.ReprintString,
                    CompanyInvoice = vw.CompanyInvoiceName,
                    CompanyInvoiceID = vw.CompanyInvoice,
                    BankNameCompanyInvoice = vw.BankName,
                    AccNoCompanyInvoice = vw.AccountNumber,
                    PPNText = vw.PPNText,
                }).ToList();

                string viewName = "~/Areas/Finance/Views/ARD/PrintInvoice/PrintLayoutInvoiceTower.cshtml";

                var html = await RazorTemplateEngine.RenderAsync(viewName, listDataHTML, _serviceProvider);
                var pdfBytes = _pdfHelper.GeneratePdfFromHtml(html);

                return File(pdfBytes, "application/pdf", "Print Invoice.pdf");

            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Print Invoice Failed", details = ex.Message });
            }
        }
        public async Task<IActionResult> ExportExcel()
        {
            try
            {
                var param = HttpContext.Request.Query["params"].ToString();
                var filter = Newtonsoft.Json.JsonConvert.DeserializeObject<vmPrintInvoiceGrid>(Common.DecodeBTOA(param));

                var data = await _gridService.GetGrid(filter).ConfigureAwait(false);

                var columnMappings = new Dictionary<string, string>
                {
                    { "InvoiceNumber", "Invoice Number" },
                    { "InvoiceStatus", "Invoice Status" },
                    { "PrintStatus", "Print Status" },
                    { "CompanyInvoice", "Company Invoice" },
                    { "CustomerInvoice", "Customer Invoice" },
                    { "InvoiceTermType", "Invoice Term Type" },
                    { "InvoiceDate", "Invoice Date" },
                    { "Currency", "Currency" },
                    { "PPNAmount", "PPN Amount" },
                    { "DiscountAmount", "Discount Amount" },
                    { "PenaltyAmount", "Penalty Amount" },
                    { "TotalInvoice", "Total Invoice" },
                    { "PPHType", "PPH Type" },
                };

                var dt = new DataTable();
                foreach (var col in columnMappings)
                    dt.Columns.Add(col.Value, typeof(string));

                foreach (var item in data)
                {
                    var row = dt.NewRow();
                    foreach (var col in columnMappings)
                    {
                        var prop = typeof(vwPrintInvoiceGrid).GetProperty(col.Key);
                        string strValue = prop?.GetValue(item)?.ToString() ?? "";
                        row[col.Value] = strValue;
                    }
                    dt.Rows.Add(row);
                }

                await Common.ExportToExcel("Print Invoice", dt, HttpContext);
                return new EmptyResult();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
    }
}
