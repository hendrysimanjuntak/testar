using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.FIN.Invoices.TaxInvoice;
using ARSystem.Web.Areas.Finance.Models.ARD.Invoices.TaxInvoice;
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
    public class TaxInvoiceController : Controller
    {
        private readonly IvwARDTaxInvoiceService _vwTaxInvoice;
        private readonly ImstARDTaxInvoiceColumnExcelService _columnExcelService;

        public static class ActionTokens
        {
            public const string Index = "eebcb4ce-4fd2-401c-a4b7-4cb2ee8867fd";
        }

        public TaxInvoiceController(IOptions<ApiModulesSettings> options,
            ImstARDTaxInvoiceColumnExcelService columnExcelService, 
            IvwARDTaxInvoiceService vwTaxInvoice)
        {
            _columnExcelService = columnExcelService;
            _vwTaxInvoice = vwTaxInvoice;
        }

        public IActionResult Index()
        {
            return View("~/Areas/Finance/Views/ARD/Invoices/TaxInvoice/Index.cshtml");
        }

        [HttpGet("Detail")]
        public async Task<IActionResult> Detail()
        {
            return View("~/Areas/Finance/Views/ARD/Invoices/TaxInvoice/Detail.cshtml");
        }

        [HttpGet("Edit")]
        public async Task<IActionResult> Edit()
        {
            var param = HttpContext.Request.Query["params"].ToString();
            var filter = Newtonsoft.Json.JsonConvert.DeserializeObject<dtTaxInvoice>(Common.DecodeBTOA(param));

            Expression<Func<vwARDTaxInvoice, bool>> vwTaxInvoice = f => true;
            var data = (await _vwTaxInvoice.GetListAsync(filter: f => f.ID == filter.trxTaxInvoiceID.GetValueOrDefault()).ConfigureAwait(false)).FirstOrDefault();

            var vm = new TaxInvoiceModel();
            vm.InvoiceNumber = data.InvoiceNumber;
            vm.TaxInvoiceNumber = data.TaxInvoiceNumber;
            vm.TaxInvoiceDate = data.TaxInvoiceDate;
            vm.Remarks = data.Remarks;

            string dataJson = Newtonsoft.Json.JsonConvert.SerializeObject(data);
            ViewBag.DataReq = dataJson;

            return View("~/Areas/Finance/Views/ARD/Invoices/TaxInvoice/Edit.cshtml", vm);
        }


        [Route("Generate/ExcelTemplate")]
        public async Task<IActionResult> GenerateExcelTemplate()
        {
            // Get Data
            Expression<Func<mstARDTaxInvoiceColumnExcel, bool>> customFilter = f => true;
            customFilter = _columnExcelService.CombineFiltersHelper(customFilter, f => f.IsActive == true)!;
            customFilter = _columnExcelService.CombineFiltersHelper(customFilter, f => f.IsUpload == true)!;

            var columnsList = await _columnExcelService.GetListAsync(filter: customFilter, orderBy: o => o.OrderBy(o => o.SortOrder)).ConfigureAwait(false);

            // Generate Header Excel from DisplayName column
            using var workbook = new XLWorkbook();
            var ws = workbook.AddWorksheet("Template");
            int col = 1;

            string templateName = "NoExist";

            foreach (var column in columnsList)
            {
                ws.Cell(1, col).Value = column.DisplayName;
                ws.Cell(1, col).Style.Font.Bold = true;

                string name = column.DisplayName.ToLower();

                if (name.Contains("date"))
                {
                    ws.Column(col).Style.NumberFormat.NumberFormatId = 14;
                }
                else if (name.Contains("amount"))
                {
                    ws.Column(col).Style.NumberFormat.NumberFormatId = 4;
                }
                else
                {
                    ws.Column(col).Style.NumberFormat.NumberFormatId = 0;
                }

                col++;
            }

            if (columnsList.Count() > 0)
            {
                // Border
                var header = ws.Range(1, 1, 1, ws.LastColumnUsed().ColumnNumber());
                header.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
                header.Style.Font.FontColor = XLColor.White;
                header.Style.Font.Bold = true;
                header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                header.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                header.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                header.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                header.Style.Alignment.WrapText = false;

                // filename excel
                templateName = "TaxInvoice_Template";
            }

            ws.Columns().Width = 30;
            ws.SheetView.FreezeRows(1);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            
            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                templateName + ".xlsx"
            );
        }
    }
}
