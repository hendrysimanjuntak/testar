using ARSystem.Application.DTOs.Master;
using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Security;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using DinkToPdf;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Scriban;
using System.Data;
using System.Text;

namespace ARSystem.Web.Areas.Accounting.Controllers.RAS
{
    [Area("Accounting")]
    [SubArea("RAS")]
    public class StopAccrueController : Controller
    {
        private readonly ApiModulesSettings _settings;
        private readonly PdfHelper _pdfHelper;
        private readonly IServiceProvider _serviceProvider;
        public static class ActionTokens
        {
            public const string Index = "41777ae3-22fe-436b-a704-ed2b858e57a6";
            public const string Request = "6c9fa714-48a2-4b25-b61b-b629077d6fb8";
            public const string Update = "09279118-647c-4412-baec-a50fe441294a";
            public const string Detail = "11464afd-23d8-46e8-a017-1cc73fbcec80";
            public const string Approval = "31b362ff-a4a4-4f03-943a-15ddff995955";
            public const string SubmitApproval = "bcc9b47e-a42a-4000-9cf2-89d8cd913901";
            public const string MasterThreshold = "34aec4cc-5939-4de0-990a-b5e30078861b";
        }

        public StopAccrueController(IOptions<ApiModulesSettings> options, PdfHelper pdfHelper, IServiceProvider serviceProvider)
        {
            _settings = options.Value;
            _pdfHelper = pdfHelper;
            _serviceProvider = serviceProvider;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var DepartmentCode = User.FindFirst(CustomClaimTypes.DepartmentCode)?.Value;
            ViewBag.DepartmentCode = DepartmentCode;
            return View("~/Areas/Accounting/Views/RAS/StopAccrue/Index.cshtml");
        }
        public async Task<IActionResult> Request()
        {
            var userDivision = User.FindFirst(CustomClaimTypes.DivisionName)?.Value;
            ViewBag.UserDivision = userDivision;
            ViewBag.UserDirectorateCode = User.FindFirst(CustomClaimTypes.DirectorateCode)?.Value;

            string endpointData = "/mstStopAccrueSettingFileSize/GetSettingCriteria";
            var uploadSetting = await Common.SendApiRequestAsync<mstStopAccrueSettingFileSizeDto>(_settings.TBIGSYSDB01_TBGARSystem, endpointData, HttpContext);
            ViewBag.MaxFileSizeMB = uploadSetting.MaxFileSizeMB;
            ViewBag.AllowedExt = string.Join(", ", uploadSetting.AllowedExt);
            ViewBag.AcceptExt = "." + string.Join(",.", uploadSetting.AllowedExt);

            return View("~/Areas/Accounting/Views/RAS/StopAccrue/Request.cshtml");
        }
        public async Task<IActionResult> Update(string trxStopAccrueID)
        {
            var userDivision = User.FindFirst(CustomClaimTypes.DivisionName)?.Value;
            ViewBag.UserDivision = userDivision;
            ViewBag.UserDirectorateCode = User.FindFirst(CustomClaimTypes.DirectorateCode)?.Value;
            ViewBag.trxStopAccrueID = trxStopAccrueID;

            string endpointData = "/mstStopAccrueSettingFileSize/GetSettingCriteria";
            var uploadSetting = await Common.SendApiRequestAsync<mstStopAccrueSettingFileSizeDto>(_settings.TBIGSYSDB01_TBGARSystem, endpointData, HttpContext);
            ViewBag.MaxFileSizeMB = uploadSetting.MaxFileSizeMB;
            ViewBag.AllowedExt = string.Join(", ", uploadSetting.AllowedExt);
            ViewBag.AcceptExt = "." + string.Join(",.", uploadSetting.AllowedExt);
            return View("~/Areas/Accounting/Views/RAS/StopAccrue/Update.cshtml");
        }
        public IActionResult Detail(string trxStopAccrueID)
        {
            ViewBag.trxStopAccrueID = trxStopAccrueID;
            return View("~/Areas/Accounting/Views/RAS/StopAccrue/Detail.cshtml");
        }
        public IActionResult Approval()
        {
            return View("~/Areas/Accounting/Views/RAS/StopAccrue/Approval.cshtml");
        }
        public IActionResult SubmitApproval(string trxStopAccrueID)
        {
            ViewBag.trxStopAccrueID = trxStopAccrueID;
            return View("~/Areas/Accounting/Views/RAS/StopAccrue/SubmitApproval.cshtml");
        }
        public IActionResult MasterThreshold()
        {
            return View("~/Areas/Accounting/Views/RAS/StopAccrue/MasterThreshold.cshtml");
        }
        public async Task<IActionResult> DownloadTemplate(string? SubmissionType)
        {
            try
            {
                var subType = Common.DecodeBTOA(SubmissionType);
                var data = new List<trxStopAccrueSONumberUploaded>();
                var columnMappings = new Dictionary<string, string>
                {
                    { "SONumber", "SONumber" },
                    { "RevenueAmount", "Accrued Amount" },
                    { "AdjustmentRevenue", "Accrued Revenue to be Adjusted" },
                    { "CompensationAmount", "Compensation Amount" },
                };
                //if (!string.IsNullOrWhiteSpace(subType) && subType.Equals("ADJUSTMENT NEGATIVE", StringComparison.OrdinalIgnoreCase))
                //{
                //    columnMappings.Add("StartEffectiveDate", "Start Effective Date");
                //    columnMappings.Add("EndEffectiveDate", "End Effective Date");
                //}
                var dt = new DataTable();
                foreach (var col in columnMappings)
                {
                    dt.Columns.Add(col.Value);
                }

                foreach (var item in data)
                {
                    var row = dt.NewRow();
                    foreach (var col in columnMappings)
                    {
                        var value = typeof(trxStopAccrueSONumberUploaded).GetProperty(col.Key)?.GetValue(item);
                        row[col.Value] = value ?? DBNull.Value;
                    }
                    dt.Rows.Add(row);
                }

                await Common.ExportToExcel("Template Upload Amount", dt, HttpContext);
                return new EmptyResult();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });

            }
        }
        public async Task<IActionResult> DownloadDocument(string trxStopAccrueID)
        {
            int ID = int.Parse(Common.DecodeBTOA((trxStopAccrueID)));
            string endpointData = $"/StopAccrue/Document?trxStopAccrueID={ID}";
            var templateData = new DocumentDto();
            try
            {
                templateData = await Common.SendApiRequestAsync<DocumentDto>(_settings.RAS, endpointData, HttpContext);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Failed to load data from API.", details = ex.Message });
            }
            string endpointTemplate = $"/mstDocumentTemplate";

            var masterTemplate = new List<mstDocumentTemplateDto>();
            try
            {
                masterTemplate = await Common.SendApiRequestAsync<List<mstDocumentTemplateDto>>(_settings.TBIGSYSDB01_TBGARSystem, endpointTemplate, HttpContext);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Failed to load data from API.", details = ex.Message });
            }
            masterTemplate = masterTemplate.Where(w => w.Module == "StopAccrue" && w.DocumentName == "AccrueReport").ToList();

            try
            {
                var template = Template.Parse(masterTemplate.Where(w => w.VariableCode == "Body").Select(s => s.Body).FirstOrDefault());
                var rendered = template.Render(templateData, member => member.Name);

                string htmlContent = rendered;
                GlobalSettings settings = new GlobalSettings()
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Landscape,
                    PaperSize = PaperKind.A3,
                    Margins = new MarginSettings { Top = 20, Bottom = 20, Left = 10, Right = 10 },
                    PageOffset = 0,
                };

                ObjectSettings objectSettings = new ObjectSettings()
                {
                    HtmlContent = htmlContent,
                    PagesCount = true,
                    WebSettings = { DefaultEncoding = "utf-8" },
                    FooterSettings = new FooterSettings
                    {
                        Left = templateData.RequestNumber + "\n© 2024 All Rights Reserved - PT TOWER BERSAMA INFRASTRUCTURE, Tbk",
                        Right = "Rahasia",
                        Center = "[page] - [toPage]",
                        FontSize = 8,
                        Spacing = 5
                    },
                };
                var pdf = _pdfHelper.GeneratePdfFromHtml(htmlContent, settings, objectSettings);

                return File(pdf, "application/pdf", "FPAA Document.pdf");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Generating Document Error: {ex.Message}");
                return BadRequest(new { error = "Generate Document Failed.", details = ex.Message });
            }

        }
        public async Task<IActionResult> ExportRequestData(string? StatusID, string? SubmissionTypeID, string? StartPeriod, string? EndPeriod)
        {
            try
            {
                string endpointUrl = "/StopAccrue/GridRequest/parameter";
                var queryParams = new List<string>();

                if (!StatusID.IsNullOrEmpty())
                    queryParams.Add("StatusID=" + Uri.EscapeDataString(StatusID));

                if (!SubmissionTypeID.IsNullOrEmpty())
                    queryParams.Add("SubmissionTypeID=" + Uri.EscapeDataString(SubmissionTypeID));

                if (!StartPeriod.IsNullOrEmpty())
                    queryParams.Add("StartPeriod=" + Uri.EscapeDataString(StartPeriod));

                if (!EndPeriod.IsNullOrEmpty())
                    queryParams.Add("EndPeriod=" + Uri.EscapeDataString(EndPeriod));

                if (queryParams.Count > 0)
                    endpointUrl += "?" + string.Join("&", queryParams);

                var data = await Common.SendApiRequestAsync<List<vwStopAccrueDto>>(
                    _settings.RAS, endpointUrl, HttpContext
                );

                var columnMappings = new Dictionary<string, string>
        {
            { "RequestNumber", "Request Number" },
            { "InitiatorName", "Initiator" },
            { "ActivityOwner", "Activity Owner" },
            { "CreatedDate", "Created Date" },
            { "StartEffectiveDate", "Start Effective Date" },
            { "EndEffectiveDate", "End Effective Date" },
            { "Status", "Activity" },
            { "SubmissionType", "Submission Type" }
        };

                var dt = new DataTable();
                foreach (var col in columnMappings)
                    dt.Columns.Add(col.Value, typeof(string));

                foreach (var item in data)
                {
                    var row = dt.NewRow();
                    foreach (var col in columnMappings)
                    {
                        var prop = typeof(vwStopAccrueDto).GetProperty(col.Key);
                        string strValue = prop?.GetValue(item)?.ToString() ?? "";
                        row[col.Value] = strValue;
                    }
                    dt.Rows.Add(row);
                }

                await Common.ExportToExcel("RequestStopAccrue", dt, HttpContext);
                return new EmptyResult();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
        public async Task<IActionResult> ExportExcelDetail(string? trxStopAccrueID)
        {
            try
            {
                string endpointUrl = "/StopAccrue/Detail";

                if (!trxStopAccrueID.IsNullOrEmpty())
                {
                    var decodedUrl = Uri.UnescapeDataString(trxStopAccrueID);

                    var decodedBytes = Convert.FromBase64String(decodedUrl);
                    var decodedString = Encoding.UTF8.GetString(decodedBytes);

                    if (!int.TryParse(decodedString, out var id))
                        throw new Exception("Invalid trxStopAccrueID");

                    endpointUrl += "/" + id;
                }

                var data = await Common.SendApiRequestAsync<List<StopAccrueSONumberDetailDTO>>(
                    _settings.RAS, endpointUrl, HttpContext
                );

                var columnMappings = new List<KeyValuePair<string, string>>
                {
                    new("SONumber", "SONumber"),
                    new("SiteID", "Site ID"),
                    new("SiteName", "Site Name"),
                    new("Company", "Company"),
                    new("Customer", "Customer"),
                    new("Product", "Tenant Type"),
                    new("RFIDate", "RFI Date"),
                    new("CategoryCase", "Category Case"),
                    new("CaseRemarks", "Case Remarks"),
                    new("PICDivision", "PIC"),
                    new("ActivityOwnerName", "Activity Owner")
                };

                        if (data.Any(x => x.SubmissionTypeID == 1))
                            columnMappings.Add(new("SACEffectiveDate", "Stop Accrue Effective Date"));

                        if (data.Any(x => x.SubmissionTypeID == 2))
                            columnMappings.Add(new("HACEndEffectiveDate", "Hold Accrue Effective Date"));

                        if (data.Any(x => x.SubmissionTypeID == 3))
                            columnMappings.Add(new("ADJEndEffectiveDate", "Adjustment Accrue Effective Date"));

                        columnMappings.AddRange(new[]
                        {
                    new KeyValuePair<string,string>("EndBapsDate", "End Lease Date"),
                    new("RevenueAmount", "Accrue Revenue Balance (Mio)"),
                    new("AdjustmentRevenue", "Accrue Revenue To Be Adjusted (Mio)"),
                    new("CapexAmount", "Capex (PO Release) (Mio)"),
                    new("CompensationAmount", "Compensation Amount (Mio)")
                });

                var dt = new DataTable();
                foreach (var col in columnMappings)
                    dt.Columns.Add(col.Value, typeof(string));

                foreach (var item in data)
                {
                    var row = dt.NewRow();
                    foreach (var col in columnMappings)
                    {
                        var prop = typeof(StopAccrueSONumberDetailDTO).GetProperty(col.Key);
                        string strValue = prop?.GetValue(item)?.ToString() ?? "";
                        row[col.Value] = strValue;
                    }
                    dt.Rows.Add(row);
                }

                await Common.ExportToExcel("RequestStopAccrueDetail", dt, HttpContext);
                return new EmptyResult();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
        public async Task<IActionResult> ExportExcelHistory(string? trxStopAccrueID)
        {
            try
            {
                string endpointUrl = "/StopAccrue/GridActivity";

                if (!trxStopAccrueID.IsNullOrEmpty())
                {
                    var decodedUrl = Uri.UnescapeDataString(trxStopAccrueID);

                    var decodedBytes = Convert.FromBase64String(decodedUrl);
                    var decodedString = Encoding.UTF8.GetString(decodedBytes);

                    if (!int.TryParse(decodedString, out var id))
                        throw new Exception("Invalid trxStopAccrueID");

                    endpointUrl += "/" + id;
                }

                var data = await Common.SendApiRequestAsync<List<vwStopAccrueActivity>>(
                    _settings.RAS, endpointUrl, HttpContext
                );

                var columnMappings = new Dictionary<string, string>
                {
                    { "Activity", "Activity" },
                    { "Status", "Status" },
                    { "ApprovalRemarks", "Remarks" },
                    { "CreatedBy", "Updated By" },
                    { "CreatedDate", "Updated Date" },
                };

                var dt = new DataTable();
                foreach (var col in columnMappings)
                    dt.Columns.Add(col.Value, typeof(string));

                foreach (var item in data)
                {
                    var row = dt.NewRow();
                    foreach (var col in columnMappings)
                    {
                        var prop = typeof(vwStopAccrueActivity).GetProperty(col.Key);
                        string strValue = prop?.GetValue(item)?.ToString() ?? "";
                        row[col.Value] = strValue;
                    }
                    dt.Rows.Add(row);
                }

                await Common.ExportToExcel("RequestStopAccrueHistory", dt, HttpContext);
                return new EmptyResult();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
        public async Task<IActionResult> ExportThreshold()
        {
            try
            {
                string endpointUrl = $"/StopAccrue/GridThreshold";

                var data = new List<vwStopAccrueThreshold>();
                data = await Common.SendApiRequestAsync<List<vwStopAccrueThreshold>>(_settings.RAS, endpointUrl, HttpContext);
                var columnMappings = new Dictionary<string, string>
                {
                    { "ID", "ID" },
                    { "DirectorateName", "Directorate Name" },
                    { "PeriodYear", "Period Year" },
                    { "Amount", "Amount" },
                    { "IsActive", "Status" },
                    { "CreatedBy", "Created By" },
                    { "CreatedDate", "Created Date" },
                    { "UpdatedBy", "Updated By" },
                    { "UpdatedDate", "Updated Date" }
                };
                var dt = new DataTable();
                foreach (var col in columnMappings)
                {
                    dt.Columns.Add(col.Value);
                }

                foreach (var item in data)
                {
                    var row = dt.NewRow();
                    foreach (var col in columnMappings)
                    {
                        var value = typeof(vwStopAccrueThreshold).GetProperty(col.Key)?.GetValue(item);
                        if (col.Key == "IsActive" && value is bool boolVal)
                        {
                            row[col.Value] = boolVal ? "Active" : "Inactive";
                        }
                        else
                        {
                            row[col.Value] = value ?? DBNull.Value;
                        }
                    }
                    dt.Rows.Add(row);
                }

                await Common.ExportToExcel("Master Threshold", dt, HttpContext);
                return new EmptyResult();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });

            }
        }
        public async Task<IActionResult> GenerateDoc()
        {
            try
            {
                var model = new trxStopAccrue { /* data diisi */ };

                var html = await RazorTemplateEngine.RenderAsync("Views/BADownTime/TestPdf.cshtml", model, _serviceProvider);
                var pdfBytes = _pdfHelper.GeneratePdfFromHtml(html);

                return File(pdfBytes, "application/pdf", "MonthlySalesReport.pdf");
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
