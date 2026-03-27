using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Data;
using ARSystem.Web.Helper;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.ReconcilePKP.BulkProcessMonitoring;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using System.Linq.Expressions;
using ARSystem.Domain.Enums.RevenueAssurance.ReconcilePKP;


namespace ARSystem.Web.Areas.RevenueAssurance.Controllers.ReconcilePKP.DataUploadValidation
{
    [Area("RevenueAssurance")]
    [SubArea("ReconcilePKP")]
    public class DataUploadValidationController : Controller
    {
        private readonly ImstRABulkTransactionDynamicColumnService _dynamicColumnService;

        public static class ActionTokens
        {
            public const string Index = "8c783392-4989-4ed2-876a-e5e147ffad19";
        }

        public DataUploadValidationController(IOptions<ApiModulesSettings> options
            , ImstRABulkTransactionDynamicColumnService dynamicColumnService)
        {
            _dynamicColumnService = dynamicColumnService;
        }

        public IActionResult Index()
        {
            return View("~/Areas/RevenueAssurance/Views/ReconcilePKP/DataUploadValidation/Index.cshtml");
        }

        [Route("Generate/ExcelTemplate")]
        public async Task<IActionResult> GenerateExcelTemplateDynamicColumn()
        {
            var param = HttpContext.Request.Query["params"].ToString();
            var filter = Newtonsoft.Json.JsonConvert.DeserializeObject<dtBulkProcessMonitoring>(Common.DecodeBTOA(param));

            // Get Data
            Expression<Func<mstRABulkTransactionDynamicColumn, bool>> customFilter = f => true;
            customFilter = _dynamicColumnService.CombineFiltersHelper(customFilter,f => f.mstRABulkTransactionModuleID == filter.ModuleID.GetValueOrDefault())!;
            customFilter = _dynamicColumnService.CombineFiltersHelper(customFilter,f => f.IsActive == true)!;
            customFilter = _dynamicColumnService.CombineFiltersHelper(customFilter,f => f.IsUpload == true)!;

            var dynamicColumnsList = await _dynamicColumnService.GetListAsync(filter: customFilter, orderBy: o => o.OrderBy(o => o.SortOrder)).ConfigureAwait(false);

            // Generate Header Excel from DisplayName column
            using var workbook = new XLWorkbook();
            var ws = workbook.AddWorksheet("Template");
            int col = 1;
           
            foreach (var column in dynamicColumnsList)
            {
                ws.Cell(1, col).Value = column.ColumnDisplayName; 
                ws.Cell(1, col).Style.Font.Bold = true;

                string name = column.ColumnDisplayName.ToLower();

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

            if (dynamicColumnsList.Count() > 0)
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
            }

            ws.Columns().Width = 25;
            ws.SheetView.FreezeRows(1);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            // filename excel
            TemplateName template = (TemplateName)filter.ModuleID.GetValueOrDefault();
            string templateName = template == 0? "NoExists" : template.ToString();

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                templateName + ".xlsx"
            );
        }
    }
}
