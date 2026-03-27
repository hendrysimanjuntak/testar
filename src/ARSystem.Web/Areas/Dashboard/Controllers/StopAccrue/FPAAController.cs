using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Modules.RAS.Dashboard;
using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ARSystem.Web.Areas.Dashboard.Controllers.FTTH
{
    [Area("Dashboard")]
    [SubArea("StopAccrue")]

    public class FPAAController : Controller
    {
        private readonly ApiModulesSettings _settings;
        private readonly IServiceProvider _serviceProvider;
        public static class ActionTokens
        {
            public const string Index = "41c92b80-004c-4a77-8cb6-f5f82acf8e53";
        }

        public FPAAController(IOptions<ApiModulesSettings> options, IServiceProvider serviceProvider)
        {
            _settings = options.Value;
            _serviceProvider = serviceProvider;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Areas/Dashboard/Views/StopAccrue/FPAA/Index.cshtml");
        }

        public async Task<IActionResult> ExportExcel(string? startDate, string? endDate, int? requestStatus, string? directorate, string? requestNumber, string? exportType)
        {
            try
            {
                if (exportType == "SONumber")
                {
                    var data = await _serviceProvider.GetRequiredService<IDashboardService>()
                                                    .GetExportBySONumber(startDate, endDate, requestStatus, directorate, requestNumber)
                                                    .ConfigureAwait(false);
                    if (data == null || !data.Any())
                        return NotFound("No data found for the given filter.");

                    using var workbook = new ClosedXML.Excel.XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Dashboard");

                    worksheet.Cell(1, 1).Value = "Request Number";
                    worksheet.Cell(1, 2).Value = "Submission Type";
                    worksheet.Cell(1, 3).Value = "Activity Status";
                    worksheet.Cell(1, 4).Value = "Company";
                    worksheet.Cell(1, 5).Value = "SO Number";
                    worksheet.Cell(1, 6).Value = "Site Name";
                    worksheet.Cell(1, 7).Value = "Customer";
                    worksheet.Cell(1, 8).Value = "Tenant Type";
                    worksheet.Cell(1, 9).Value = "RFI Date";
                    worksheet.Cell(1, 10).Value = "End Lease Date BAPS";
                    worksheet.Cell(1, 11).Value = "Dismantle Date Perangkat";
                    worksheet.Cell(1, 12).Value = "Saldo Accrue";
                    worksheet.Cell(1, 13).Value = "Amount to be Adjusted";
                    worksheet.Cell(1, 14).Value = "Capex";
                    worksheet.Cell(1, 15).Value = "Category Case";
                    worksheet.Cell(1, 16).Value = "Detail Case";
                    worksheet.Cell(1, 17).Value = "Root Cause";
                    worksheet.Cell(1, 18).Value = "Remarks / History";
                    worksheet.Cell(1, 19).Value = "Risk Mitigation";
                    worksheet.Cell(1, 20).Value = "Action Plan";
                    worksheet.Cell(1, 21).Value = "Compensation";
                    worksheet.Cell(1, 22).Value = "PIC RootCause";
                    worksheet.Cell(1, 23).Value = "Effective Date (Stop Accrue)";
                    worksheet.Cell(1, 24).Value = "Start Effective Date (Hold/Adjustment Accrue)";
                    worksheet.Cell(1, 25).Value = "End Effective Date (Hold/Adjustment Accrue)";
                    worksheet.Cell(1, 26).Value = "Initiator";
                    worksheet.Cell(1, 27).Value = "Department";

                    worksheet.Range(1, 1, 1, 27).SetAutoFilter();
                    worksheet.SheetView.FreezeRows(1);
                    var header = worksheet.Range(1, 1, 1, 27);
                    header.Style.Font.Bold = true;
                    header.Style.Fill.BackgroundColor = XLColor.LightGray;

                    int row = 2;
                    foreach (var item in data)
                    {
                        worksheet.Cell(row, 1).Value = item.RequestNumber;
                        worksheet.Cell(row, 2).Value = item.SubmissionType;
                        worksheet.Cell(row, 3).Value = item.Status;
                        worksheet.Cell(row, 4).Value = item.CompanyName;
                        worksheet.Cell(row, 5).Value = item.SONumber;
                        worksheet.Cell(row, 6).Value = item.SiteName;
                        worksheet.Cell(row, 7).Value = item.CustomerID;
                        worksheet.Cell(row, 8).Value = item.TenantTypeCategory;
                        worksheet.Cell(row, 9).Value = item.RFIDate?.ToString("dd-MMM-yyyy") ?? "";
                        worksheet.Cell(row, 10).Value = item.RentalEndDate?.ToString("dd-MMM-yyyy") ?? "";
                        worksheet.Cell(row, 11).Value = item.DismantleDate?.ToString("dd-MMM-yyyy") ?? "";
                        worksheet.Cell(row, 12).Value = item.RevenueAmount;
                        worksheet.Cell(row, 12).Style.NumberFormat.Format = "0.00";
                        worksheet.Cell(row, 12).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        worksheet.Cell(row, 13).Value = item.AdjustmentRevenue;
                        worksheet.Cell(row, 13).Style.NumberFormat.Format = "0.00";
                        worksheet.Cell(row, 13).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        worksheet.Cell(row, 14).Value = item.CapexAmount;
                        worksheet.Cell(row, 14).Style.NumberFormat.Format = "0.00";
                        worksheet.Cell(row, 14).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        worksheet.Cell(row, 15).Value = item.Category;
                        worksheet.Cell(row, 16).Value = item.DetailName;
                        worksheet.Cell(row, 17).Value = item.RootCause;
                        worksheet.Cell(row, 18).Value = item.Remarks;
                        worksheet.Cell(row, 19).Value = item.RiskMitigation;
                        worksheet.Cell(row, 20).Value = item.ActivityPlan;
                        worksheet.Cell(row, 21).Value = item.CompensationAmount;
                        worksheet.Cell(row, 21).Style.NumberFormat.Format = "0.00";
                        worksheet.Cell(row, 21).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        worksheet.Cell(row, 22).Value = item.PIC;
                        worksheet.Cell(row, 23).Value = item.EffectiveDate?.ToString("dd-MMM-yyyy") ?? ""; ;
                        worksheet.Cell(row, 24).Value = item.StartEffectiveDate?.ToString("dd-MMM-yyyy") ?? ""; ;
                        worksheet.Cell(row, 25).Value = item.EndEffectiveDate?.ToString("dd-MMM-yyyy") ?? ""; ;
                        worksheet.Cell(row, 26).Value = item.Initiator;
                        worksheet.Cell(row, 27).Value = item.Department;
                        row++;
                    }

                    worksheet.Columns().AdjustToContents();

                    using var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    var fileName = $"Export by SONumber_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                    return File(content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName);
                }
                else
                {
                    var data = await _serviceProvider.GetRequiredService<IDashboardService>()
                                                    .GetExportByRequestNumber(startDate, endDate, directorate, requestNumber)
                                                    .ConfigureAwait(false);

                    if (data == null || !data.Any())
                        return NotFound("No data found for the given filter.");

                    using var workbook = new ClosedXML.Excel.XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Dashboard");

                    var firstItem = (IDictionary<string, object>)data.First();

                    var excludedColumns = new[] { "RequestNumber", "TotalSONumb", "TotalAdjustment", "ActivityStatus",  "Initiator", "SubmissionType", "TipePengajuan", "TotalLT", "IsChange" };

                    var allColumns = firstItem.Keys
                        .Where(k => !excludedColumns.Contains(k))
                        .ToList();

                    var columnGroups = allColumns
                        .Select(col => new
                        {
                            ColumnName = col,
                            BaseName = GetBaseName(col),
                            Iteration = GetIteration(col),
                            SortOrder = GetSortOrder(col)
                        })
                        .OrderBy(x => x.SortOrder)
                        .ThenBy(x => x.Iteration)
                        .ToList();

                    string GetBaseName(string propName)
                    {
                        var parts = propName.Split('_');
                        return parts[0];
                    }

                    string GetIteration(string propName)
                    {
                        var parts = propName.Split('_');
                        if (parts.Length == 1) return "";
                        return string.Join("_", parts.Skip(1));
                    }

                    int GetSortOrder(string propName)
                    {
                        var baseName = GetBaseName(propName);
                        var order = new Dictionary<string, int>
                        {
                            { "SubmitRequest", 1 },
                            { "DivHeadVerification", 2 },
                            { "ChiefVerification", 3 },
                            { "RequestRevision", 4 },
                            { "ApprovalPICRootCause", 5 },
                            { "ApprovalChiefRootCause", 6 },
                            { "RevisionRootCause", 7 },
                            { "ChiefSOWRecommendation", 8 },
                            { "ApprovalPanelling", 9 },
                            { "PanellingRevision", 10 },
                            { "Finish", 11 }
                        };
                        return order.ContainsKey(baseName) ? order[baseName] : 999;
                    }

                    string GetDisplayName(string propName)
                    {
                        var baseName = GetBaseName(propName);
                        var iteration = GetIteration(propName);

                        var displayNames = new Dictionary<string, string>
                        {
                            { "SubmitRequest", "Submit Request" },
                            { "DivHeadVerification", "Div Head Verification" },
                            { "ChiefVerification", "Chief Verification" },
                            { "RequestRevision", "Request Revision" },
                            { "ApprovalPICRootCause", "Approval PIC RootCause" },
                            { "ApprovalChiefRootCause", "Approval Chief RootCause" },
                            { "RevisionRootCause", "Revision RootCause" },
                            { "ChiefSOWRecommendation", "Chief SOW Recommendation" },
                            { "ApprovalPanelling", "Approval Panelling" },
                            { "PanellingRevision", "Panelling Revision" },
                            { "Finish", "Finish" }
                        };

                        var baseDisplay = displayNames.ContainsKey(baseName) ? displayNames[baseName] : baseName;

                        if (string.IsNullOrEmpty(iteration))
                            return baseDisplay;

                        if (baseName == "ApprovalPanelling")
                            return $"{baseDisplay} {iteration.Replace("_", "-")}";
                        else
                            return $"{baseDisplay} {iteration}";
                    }

                    int currentCol = 1;

                    worksheet.Cell(1, currentCol).Value = "Request Number";
                    worksheet.Range(1, currentCol, 2, currentCol).Merge();
                    currentCol++;

                    worksheet.Cell(1, currentCol).Value = "Jumlah SO Number";
                    worksheet.Range(1, currentCol, 2, currentCol).Merge();
                    currentCol++;

                    worksheet.Cell(1, currentCol).Value = "Jumlah Penyesuaian";
                    worksheet.Range(1, currentCol, 2, currentCol).Merge();
                    currentCol++;

                    worksheet.Cell(1, currentCol).Value = "Activity Status";
                    worksheet.Range(1, currentCol, 2, currentCol).Merge();
                    currentCol++;

                    worksheet.Cell(1, currentCol).Value = "Initiator";
                    worksheet.Range(1, currentCol, 2, currentCol).Merge();
                    currentCol++;

                    worksheet.Cell(1, currentCol).Value = "Tipe Pengajuan";
                    worksheet.Range(1, currentCol, 2, currentCol).Merge();
                    currentCol++;

                    foreach (var colGroup in columnGroups)
                    {
                        int startCol = currentCol;
                        int endCol = currentCol + 4;

                        worksheet.Range(1, startCol, 1, endCol).Merge();
                        worksheet.Cell(1, startCol).Value = GetDisplayName(colGroup.ColumnName);

                        worksheet.Cell(2, currentCol).Value = "Action By";
                        worksheet.Cell(2, currentCol + 1).Value = "Action Date";
                        worksheet.Cell(2, currentCol + 2).Value = "Log Text";
                        worksheet.Cell(2, currentCol + 3).Value = "Follow Up";
                        worksheet.Cell(2, currentCol + 4).Value = "LT";

                        currentCol += 5;
                    }

                    worksheet.Cell(1, currentCol).Value = "Total Leadtime";
                    worksheet.Range(1, currentCol, 2, currentCol).Merge();
                    currentCol++;

                    worksheet.Cell(1, currentCol).Value = "Is Change";
                    worksheet.Range(1, currentCol, 2, currentCol).Merge();

                    int totalColumns = currentCol;

                    var headerRange = worksheet.Range(1, 1, 2, totalColumns);
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                    headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    worksheet.Range(2, 1, 2, 6).SetAutoFilter();
                    worksheet.Range(2, totalColumns - 1, 2, totalColumns).SetAutoFilter();
                    worksheet.SheetView.FreezeRows(2);

                    int row = 3;
                    foreach (var item in data)
                    {
                        var itemDict = (IDictionary<string, object>)item;
                        int col = 1;

                        worksheet.Cell(row, col++).Value = itemDict.ContainsKey("RequestNumber")
                            ? itemDict["RequestNumber"]?.ToString() ?? "-"
                            : "-";

                        var jumlahSO = itemDict.ContainsKey("TotalSONumb")
                            ? itemDict["TotalSONumb"]?.ToString() ?? "0"
                            : "0";
                        int totalSO = 0;
                        int.TryParse(jumlahSO, out totalSO);
                        worksheet.Cell(row, col).Value = totalSO;
                        worksheet.Cell(row, col).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        col++;

                        var jumlahPenyesuaian = itemDict.ContainsKey("TotalAdjustment")
                            ? itemDict["TotalAdjustment"]?.ToString() ?? "0"
                            : "0";
                        decimal valueAdjust = 0;
                        decimal.TryParse(jumlahPenyesuaian, out valueAdjust);
                        worksheet.Cell(row, col).Value = valueAdjust;
                        worksheet.Cell(row, col).Style.NumberFormat.Format = "0.00";
                        worksheet.Cell(row, col).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        col++;

                        worksheet.Cell(row, col++).Value = itemDict.ContainsKey("ActivityStatus")
                            ? itemDict["ActivityStatus"]?.ToString() ?? "-"
                            : "-";

                        worksheet.Cell(row, col++).Value = itemDict.ContainsKey("Initiator")
                            ? itemDict["Initiator"]?.ToString() ?? "-"
                            : "-";

                        worksheet.Cell(row, col++).Value = itemDict.ContainsKey("SubmissionType")
                            ? itemDict["SubmissionType"]?.ToString() ?? "-"
                            : "-";

                        foreach (var colGroup in columnGroups)
                        {
                            var value = itemDict.ContainsKey(colGroup.ColumnName)
                                ? itemDict[colGroup.ColumnName]?.ToString()
                                : null;

                            var parts = value?.Split(new[] { "; " }, StringSplitOptions.None) ?? new string[5];

                            while (parts.Length < 5)
                            {
                                parts = parts.Concat(new[] { "-" }).ToArray();
                            }

                            worksheet.Cell(row, col++).Value = parts[0] ?? "-";
                            worksheet.Cell(row, col++).Value = parts[1] ?? "-";
                            worksheet.Cell(row, col++).Value = parts[2] ?? "-";
                            worksheet.Cell(row, col++).Value = parts[3] ?? "-";
                            worksheet.Cell(row, col++).Value = parts[4] ?? "-";
                        }

                        var totalLT = itemDict.ContainsKey("TotalLT")
                            ? itemDict["TotalLT"]?.ToString() ?? "0"
                            : "0";
                        worksheet.Cell(row, col).Value = $"{totalLT} Hari";
                        worksheet.Cell(row, col).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        col++;

                        var isChange = itemDict.ContainsKey("IsChange") ? itemDict["IsChange"] : null;
                        string isChangeText = "-";
                        if (isChange != null)
                        {
                            if (isChange is bool boolValue)
                            {
                                isChangeText = boolValue ? "Ya" : "Tidak";
                            }
                            else if (int.TryParse(isChange.ToString(), out int intValue))
                            {
                                isChangeText = intValue == 1 ? "Ya" : "Tidak";
                            }
                        }
                        worksheet.Cell(row, col).Value = isChangeText;
                        worksheet.Cell(row, col).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        row++;
                    }

                    worksheet.Columns().AdjustToContents();

                    worksheet.Column(2).Width = 20;
                    worksheet.Column(3).Width = 20;
                    worksheet.Column(72).Width = 20;
                    worksheet.Column(73).Width = 20;

                    using var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    var fileName = $"Export by Request Number_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

                    return File(content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName);
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Failed to export Excel: {ex.Message}");
            }
        }
    }
}
