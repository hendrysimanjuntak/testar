using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace ARSystem.Web.Areas.Finance.Controllers.ARR.ReceiptDateFromCustomer
{
    [Area("Finance")]
    [SubArea("ARR")]
    public class ReceiptDateFromCustomerController : Controller
    {
        public ReceiptDateFromCustomerController()
        {
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Areas/Finance/Views/ARR/ReceiptDateFromCustomer/Index.cshtml");
        }

        public IActionResult UploadReceiptDate()
        {
            return View("~/Areas/Finance/Views/ARR/ReceiptDateFromCustomer/UploadReceiptDate.cshtml");
        }

        public async Task<IActionResult> DownloadTemplate()
        {
            try
            {
                var dt = new DataTable();
                dt.Columns.Add("InvoiceNumber", typeof(string));
                dt.Columns.Add("ReceiptDateFromCustomer", typeof(DateTime)); 

                var row = dt.NewRow();
                row["InvoiceNumber"] = "INV-EXAMPLE-001";
                row["ReceiptDateFromCustomer"] = DateTime.Today;
                dt.Rows.Add(row);

                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("Template");

                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    var cell = ws.Cell(1, i + 1);
                    cell.Value = dt.Columns[i].ColumnName;
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Fill.BackgroundColor = XLColor.DodgerBlue;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                }

                ws.Range(1, 1, 1, dt.Columns.Count).SetAutoFilter();

                for (int r = 0; r < dt.Rows.Count; r++)
                {
                    for (int c = 0; c < dt.Columns.Count; c++)
                    {
                        var value = dt.Rows[r][c];

                        if (value is DateTime dateValue)
                        {
                            ws.Cell(r + 2, c + 1).SetValue(dateValue);
                        }
                        else
                        {
                            ws.Cell(r + 2, c + 1).SetValue(value?.ToString());
                        }
                    }
                }

                var colIndex = dt.Columns.IndexOf("ReceiptDateFromCustomer") + 1;
                ws.Column(colIndex).Style.DateFormat.Format = "yyyy-MM-dd";

                ws.Columns().AdjustToContents();

                using var ms = new MemoryStream();
                wb.SaveAs(ms);
                ms.Position = 0;

                return File(
                    ms.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "TemplateUploadReceiptDate.xlsx"
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = "Export Excel Failed",
                    details = ex.Message
                });
            }
        }
    }
}
