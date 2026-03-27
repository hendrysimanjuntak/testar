using ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceiveFTTH;
using ARSystem.Domain.Models.ViewModels.FIN.BAPSReceiveFTTH;
using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.Web.Areas.Finance.Controllers.ARD
{
    [Area("Finance")]
    [SubArea("ARD")]
    public class BAPSReceiveFTTHController : Controller
    {
        public readonly IServiceProvider _serviceProvider;
        public static class ActionTokens
        {
            //public const string Index = "d3490b72-3ca7-4422-b358-c14b4134791b";
        }
        public BAPSReceiveFTTHController(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Areas/Finance/Views/ARD/BAPSReceiveFTTH/Index.cshtml");
        }
        public async Task<IActionResult> ExportExcel()
        {
            try
            {
                var param = HttpContext.Request.Query["params"].ToString();
                var filter = Newtonsoft.Json.JsonConvert.DeserializeObject<vmBAPSReceiveFTTHGrid>(Common.DecodeBTOA(param));

                if (filter.IsSONumb == false)
                {
                    var data = await _serviceProvider.GetRequiredService<IBAPSReceiveFTTHGridService>().GetList(filter).ConfigureAwait(false);
                    if (data == null || !data.Any())
                        return NotFound("No data found for the given filter.");

                    using var workbook = new ClosedXML.Excel.XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("DocumentNumber");

                    worksheet.Cell(1, 1).Value = "Document Number";
                    worksheet.Cell(1, 2).Value = "Company ID";
                    worksheet.Cell(1, 3).Value = "Customer ID";
                    worksheet.Cell(1, 4).Value = "BAPS Type";
                    worksheet.Cell(1, 5).Value = "Source Data";
                    worksheet.Cell(1, 6).Value = "Start Invoice Date";
                    worksheet.Cell(1, 7).Value = "End Invoice Date";
                    worksheet.Cell(1, 8).Value = "Total Amount";
                    worksheet.Cell(1, 9).Value = "Total SONumb";

                    worksheet.Range(1, 1, 1, 9).SetAutoFilter();
                    worksheet.SheetView.FreezeRows(1);
                    var header = worksheet.Range(1, 1, 1, 9);
                    header.Style.Font.Bold = true;
                    header.Style.Fill.BackgroundColor = XLColor.LightGray;

                    int row = 2;
                    foreach (var item in data)
                    {
                        worksheet.Cell(row, 1).Value = item.DocumentNumber;
                        worksheet.Cell(row, 2).Value = item.CompanyID;
                        worksheet.Cell(row, 3).Value = item.CustomerID;
                        worksheet.Cell(row, 4).Value = item.BAPSType;
                        worksheet.Cell(row, 5).Value = item.SourceData;
                        worksheet.Cell(row, 6).Value = item.StartInvoiceDate;
                        worksheet.Cell(row, 7).Value = item.EndInvoiceDate;
                        worksheet.Cell(row, 8).Value = item.Amount;
                        worksheet.Cell(row, 8).Style.NumberFormat.Format = "0.00";
                        worksheet.Cell(row, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        worksheet.Cell(row, 9).Value = item.TotalSONumb;
                        row++;
                    }

                    worksheet.Columns().AdjustToContents();

                    using var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    var fileName = $"Export by DocNumb_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                    return File(content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName);
                }
                else
                {
                    var data = await _serviceProvider.GetRequiredService<IBAPSReceiveFTTHDetailService>().GetList(filter).ConfigureAwait(false);

                    if (data == null || !data.Any())
                        return NotFound("No data found.");

                    using var workbook = new ClosedXML.Excel.XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Detail");

                    // Define headers
                    string[] headers = {
                        "SO Number", "Site ID", "Site Name", "Site ID Customer", "Company ID",
                        "Customer ID", "Product Type", "BAPS Type", "Power Type", "Length FO",
                        "BAPS Number", "PO Number", "Company Invoice", "Customer Invoice",
                        "Invoice Type", "Invoice Term Type", "Start Invoice Date", "End Invoice Date",
                        "Start Lease Date", "End Lease Date", "Dismantle Date", "Submit RTI Date",
                        "PPH Type", "Is Loss PPN", "Base Lease Currency", "Base Lease Price",
                        "Service Currency", "Service Price", "Total Amount", "PPN Amount",
                        "Loss PPN Amount", "Equipment Status"
                    };

                    // Apply headers
                    for (int i = 0; i < headers.Length; i++)
                    {
                        worksheet.Cell(1, i + 1).Value = headers[i];
                    }

                    // Header styling
                    var headerRange = worksheet.Range(1, 1, 1, headers.Length);
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                    headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    headerRange.SetAutoFilter();
                    worksheet.SheetView.FreezeRows(1);

                    int row = 2;
                    foreach (var item in data)
                    {
                        worksheet.Cell(row, 1).Value = item.SoNumber ?? "-";
                        worksheet.Cell(row, 2).Value = item.SiteID ?? "-";
                        worksheet.Cell(row, 3).Value = item.SiteName ?? "-";
                        worksheet.Cell(row, 4).Value = item.SiteIDCustomer ?? "-";
                        worksheet.Cell(row, 5).Value = item.CompanyID ?? "-";
                        worksheet.Cell(row, 6).Value = item.CustomerID ?? "-";
                        worksheet.Cell(row, 7).Value = item.ProductType ?? "-";
                        worksheet.Cell(row, 8).Value = item.BAPSType ?? "-";
                        worksheet.Cell(row, 9).Value = item.PowerType ?? "-";
                        worksheet.Cell(row, 10).Value = item.LengthFO.ToString() ?? "-";
                        worksheet.Cell(row, 11).Value = item.BAPSNumber ?? "-";
                        worksheet.Cell(row, 12).Value = item.PONumber ?? "-";
                        worksheet.Cell(row, 13).Value = item.CompanyInvoice ?? "-";
                        worksheet.Cell(row, 14).Value = item.CustomerInvoice ?? "-";
                        worksheet.Cell(row, 15).Value = item.InvoiceType ?? "-";
                        worksheet.Cell(row, 16).Value = item.InvoiceTermType ?? "-";

                        worksheet.Cell(row, 17).Value = item.StartInvoiceDate;
                        worksheet.Cell(row, 18).Value = item.EndInvoiceDate;
                        worksheet.Cell(row, 19).Value = item.StartLeaseDate;
                        worksheet.Cell(row, 20).Value = item.EndLeaseDate;
                        worksheet.Cell(row, 21).Value = item.DismantleDate;
                        worksheet.Cell(row, 22).Value = item.SubmitRTIDate;

                        worksheet.Range(row, 17, row, 22).Style.DateFormat.Format = "dd-MMM-yyyy";

                        worksheet.Cell(row, 23).Value = item.PPHType ?? "-";
                        worksheet.Cell(row, 24).Value = item.IsLossPPN == true ? "CLAIM" :
                                                         item.IsLossPPN == false ? "NO" : "-";
                        worksheet.Cell(row, 25).Value = item.BaseLeaseCurrency ?? "-";

                        worksheet.Cell(row, 26).Value = item.BaseLeasePrice ?? 0;
                        worksheet.Cell(row, 27).Value = item.ServiceCurrency ?? "-";
                        worksheet.Cell(row, 28).Value = item.ServicePrice ?? 0;
                        worksheet.Cell(row, 29).Value = item.TotalAmount ?? 0;
                        worksheet.Cell(row, 30).Value = item.PPNAmount ?? 0;
                        worksheet.Cell(row, 31).Value = item.LossPPNAmount ?? 0;

                        var currencyColumns = new[] { 26, 28, 29, 30, 31 };
                        foreach (var col in currencyColumns)
                        {
                            worksheet.Cell(row, col).Style.NumberFormat.Format = "#,##0.00";
                            worksheet.Cell(row, col).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        }

                        worksheet.Cell(row, 32).Value = item.EquipmentStatus ?? "-";

                        row++;
                    }

                    worksheet.Columns().AdjustToContents();

                    using var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    var fileName = $"Export by SONum{DateTime.Now:yyyyMMddHHmmss}.xlsx";

                    return File(content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
        public IActionResult History()
        {
            return View("~/Areas/Finance/Views/ARD/BAPSReceiveFTTH/History.cshtml");
        }
    }
}
