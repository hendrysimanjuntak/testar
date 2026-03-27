using System.Data;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceive;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FIN.BAPSReceive;
using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.Web.Areas.Finance.Controllers.ARD
{
    [Area("Finance")]
    [SubArea("ARD")]
    public class BAPSReceiveController : Controller
    {

        private readonly IBAPSReceiveGridService _gridService;
        public static class ActionTokens
        {
            public const string Index = "d3490b72-3ca7-4422-b358-c14b4134791b";
        }
        public BAPSReceiveController(
            IBAPSReceiveGridService gridService
        )
        {
            _gridService = gridService;
        }
        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Areas/Finance/Views/ARD/BAPSReceive/Index.cshtml");
        }
        public async Task<IActionResult> DownloadTemplate()
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Template Upload SO");

                    var headerCell = worksheet.Cell(1, 1);
                    headerCell.Value = "SONumber";

                    headerCell.Style.Font.Bold = true;
                    headerCell.Style.Font.FontColor = XLColor.White;
                    headerCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
                    headerCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    headerCell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Range("A1:A1").SetAutoFilter();
                    worksheet.Range("A2:A10000").Style.NumberFormat.Format = "@";

                    worksheet.Column(1).Width = 25;

                    using (var memoryStream = new MemoryStream())
                    {
                        workbook.SaveAs(memoryStream);
                        memoryStream.Position = 0;

                        var fileName = $"Template_Upload_SO_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                        HttpResponse response = HttpContext.Response;
                        response.Clear();
                        response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        response.Headers.Add("Content-Disposition", $"attachment;filename={fileName}");

                        await memoryStream.CopyToAsync(response.Body);
                        await response.Body.FlushAsync();

                        return new EmptyResult();
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
        public IActionResult Detail()
        {
            return View("~/Areas/Finance/Views/ARD/BAPSReceive/Detail.cshtml");
        }
        public async Task<IActionResult> ExportExcel()
        {
            try
            {
                var param = HttpContext.Request.Query["params"].ToString();
                var filter = Newtonsoft.Json.JsonConvert.DeserializeObject<vmBAPSReceiveGrid>(Common.DecodeBTOA(param));

                if (filter.SONumberList != null && filter.SONumberList.Any())
                {
                    var data = await _gridService.GetListWithSO(filter).ConfigureAwait(false);

                    var columnMappings = new Dictionary<string, string>
                    {
                        { "SONumber", "SONumber" },
                        { "SiteIDCustomer", "Site ID Customer" },
                        { "SiteID", "Site ID" },
                        { "SiteName", "Site Name" },
                        { "CompanyID", "Company ID" },
                        { "CustomerID", "Customer" },
                        { "ProductType", "Product Type" },
                        { "BapsType", "BAPS Type" },
                        { "PowerType", "Power Type" },
                        { "LengthFO", "Length FO" },
                        { "BAPSNumber", "BAPS Number" },
                        { "PONumber", "PO Number" },
                        { "CompanyInvoice", "Company Invoice" },
                        { "CustomerInvoice", "Customer Invoice" },
                        { "InvoiceType", "Invoice Type" },
                        { "InvoiceTermType", "Invoice Term Type" },
                        { "StartDateInvoice", "Start Date Invoice" },
                        { "EndDateInvoice", "End Date Invoice" },
                        { "StartLeaseDate", "Start Lease Date" },
                        { "EndLeaseDate", "End Lease Date" },
                        { "DismantleDate", "Dismantle Date" },
                        { "SubmitRTIDate", "Submit RTI Date" },
                        { "PPHType", "PPH Type" },
                        { "IsLossPPN", "Is Loss PPN" },
                        { "Currency", "Currency" },
                        { "BasicPrice", "Basic Price" },
                        { "MaintenancePrice", "Maintenance Price" },
                        { "Amount", "Amount" },
                        { "PPNAmount", "PPN Amount" },
                        { "LossPPNAmount", "Loss PPN Amount" },
                        { "StatusEquipment", "Status Equipment" }
                    };

                    var dt = new DataTable();
                    foreach (var col in columnMappings)
                        dt.Columns.Add(col.Value, typeof(string));

                    foreach (var item in data)
                    {
                        var row = dt.NewRow();
                        foreach (var col in columnMappings)
                        {
                            var prop = typeof(vmBAPSReceiveGrid).GetProperty(col.Key);
                            string strValue = prop?.GetValue(item)?.ToString() ?? "";
                            row[col.Value] = strValue;
                        }
                        dt.Rows.Add(row);
                    }
                    await Common.ExportToExcel("BAPS Receive", dt, HttpContext);
                    return new EmptyResult();
                }
                else
                {
                    var data = await _gridService.GetList(filter).ConfigureAwait(false);

                    var columnMappings = new Dictionary<string, string>
                    {
                        { "SONumber", "SONumber" },
                        { "SiteIDCustomer", "Site ID Customer" },
                        { "SiteID", "Site ID" },
                        { "SiteName", "Site Name" },
                        { "CompanyID", "Company ID" },
                        { "CustomerID", "Customer" },
                        { "Product", "Product Type" },
                        { "BapsType", "BAPS Type" },
                        { "PowerType", "Power Type" },
                        { "LengthFO", "Length FO" },
                        { "BAPSNumber", "BAPS Number" },
                        { "PONumber", "PO Number" },
                        { "mstCompanyInvoiceID", "Company Invoice" },
                        { "mstCustomerInvoiceID", "Customer Invoice" },
                        { "InvoiceType", "Invoice Type" },
                        { "InvoiceTermType", "Invoice Term Type" },
                        { "StartDateInvoice", "Start Date Invoice" },
                        { "EndDateInvoice", "End Date Invoice" },
                        { "StartLeaseDate", "Start Lease Date" },
                        { "EndLeaseDate", "End Lease Date" },
                        { "DismantleDate", "Dismantle Date" },
                        { "SubmitRTIDate", "Submit RTI Date" },
                        { "PPHType", "PPH Type" },
                        { "IsLossPPN", "Is Loss PPN" },
                        { "Currency", "Currency" },
                        { "BasicPrice", "Basic Price" },
                        { "MaintenancePrice", "Maintenance Price" },
                        { "Amount", "Amount" },
                        { "PPNAmount", "PPN Amount" },
                        { "LossPPNAmount", "Loss PPN Amount" },
                        { "StatusEquipment", "Status Equipment" }
                    };

                    var dt = new DataTable();
                    foreach (var col in columnMappings)
                        dt.Columns.Add(col.Value, typeof(string));

                    foreach (var item in data)
                    {
                        var row = dt.NewRow();
                        foreach (var col in columnMappings)
                        {
                            var prop = typeof(vwBAPSReceive).GetProperty(col.Key);
                            string strValue = prop?.GetValue(item)?.ToString() ?? "";
                            row[col.Value] = strValue;
                        }
                        dt.Rows.Add(row);
                    }
                    await Common.ExportToExcel("BAPS Receive", dt, HttpContext);
                    return new EmptyResult();
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
    }
}
