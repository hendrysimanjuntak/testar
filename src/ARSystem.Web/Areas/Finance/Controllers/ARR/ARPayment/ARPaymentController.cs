using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace ARSystem.Web.Areas.Finance.Controllers.ARR.ARPayment
{
    [Area("Finance")]
    [SubArea("ARR")]
    public class ARPaymentController : Controller
    {
        public ARPaymentController()
        {
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Areas/Finance/Views/ARR/ARPayment/Index.cshtml");
        }

        public IActionResult AddNewPayment()
        {
            return View("~/Areas/Finance/Views/ARR/ARPayment/InputPayment.cshtml");
        }
        public async Task<IActionResult> DownloadTemplate()
        {
            try
            {
                using var workbook = new XLWorkbook();
                var ws = workbook.Worksheets.Add("Sheet1");

                double[] widths = { 20, 18, 13.55, 22.44, 16.44, 15.22, 12.55, 12.44, 15.44, 15.44, 15.44, 15.44 };
                for (int i = 0; i < widths.Length; i++)
                    ws.Column(i + 1).Width = widths[i];

                string[] headers = {
                    "Invoice Number","Document Payment","Company Code","Bank Account Number","Paid Date",
                    "Paid Amount","Rounding","WAPU","RTGS","Penalty","PPN is Expired","PPH Type (%)"
                };
                for (int col = 1; col <= headers.Length; col++)
                {
                    var cell = ws.Cell(1, col);
                    cell.SetValue(headers[col - 1]);
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.FontSize = 11;
                    cell.Style.Fill.BackgroundColor = XLColor.Yellow;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                void SetCellDecimal(IXLCell cell)
                {
                    cell.Clear();
                    cell.Style.NumberFormat.Format = "0.00"; 
                    cell.Style.Font.FontSize = 11;
                    cell.Style.Font.FontColor = XLColor.FromArgb(64, 64, 64);
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                void SetCellInt(IXLCell cell)
                {
                    cell.Clear(); 
                    cell.Style.NumberFormat.Format = "0"; 
                    cell.Style.Font.FontSize = 11;
                    cell.Style.Font.FontColor = XLColor.FromArgb(64, 64, 64);
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                void SetCellString(IXLCell cell)
                {
                    cell.Clear(); 
                    cell.Style.Font.FontSize = 11;
                    cell.Style.Font.FontColor = XLColor.FromArgb(64, 64, 64);
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                void SetCellDate(IXLCell cell)
                {
                    cell.Clear(); 
                    cell.Style.NumberFormat.Format = "yyyy-MM-dd";
                    cell.Style.Font.FontSize = 11;
                    cell.Style.Font.FontColor = XLColor.FromArgb(64, 64, 64);
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                for (int row = 2; row <= 2001; row++)
                {
                    SetCellString(ws.Cell(row, 1));   // Invoice Number
                    SetCellString(ws.Cell(row, 2));   // Document Payment
                    SetCellString(ws.Cell(row, 3));   // Company Code
                    SetCellString(ws.Cell(row, 4));   // Bank Account
                    SetCellDate(ws.Cell(row, 5));     // Paid Date
                    SetCellDecimal(ws.Cell(row, 6));  // Paid Amount
                    SetCellDecimal(ws.Cell(row, 7));  // Rounding
                    SetCellDecimal(ws.Cell(row, 8));  // WAPU
                    SetCellDecimal(ws.Cell(row, 9));  // RTGS
                    SetCellDecimal(ws.Cell(row, 10)); // Penalty
                    SetCellDecimal(ws.Cell(row, 11)); // PPN is Expired
                    SetCellInt(ws.Cell(row, 12));     // PPH Type
                }

                using var stream = new MemoryStream();
                workbook.SaveAs(stream);

                return File(
                    stream.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "TemplateARPaymentBulky.xlsx"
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
