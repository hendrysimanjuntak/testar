using System.Data;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.TowerSAP;
using ARSystem.Domain.Models.ViewModels.FIN.TowerSAP;
using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ARSystem.Web.Areas.Finance.Controllers.ARR
{
    [Area("Finance")]
    [SubArea("ARR")]
    public class TowerSAPController : Controller
    {

        private readonly ApiModulesSettings _settings;
        private readonly IServiceProvider _serviceProvider;
        private readonly ITowerSAPGridService _gridService;
        public static class ActionTokens
        {
            public const string Index = "461f121f-15f3-43b4-b0de-8f873ec0a122";
        }
        public TowerSAPController(
            IOptions<ApiModulesSettings> options,
            IServiceProvider serviceProvider,
            ITowerSAPGridService gridService
        )
        {
            _settings = options.Value;
            _serviceProvider = serviceProvider;
            _gridService = gridService;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Areas/Finance/Views/ARR/TowerSAP/Index.cshtml");
        }
        public IActionResult Detail()
        {
            var param = HttpContext.Request.Query["params"].ToString();
            var filter = Newtonsoft.Json.JsonConvert.DeserializeObject<vmTowerSAP>(Common.DecodeBTOA(param));

            ViewBag.ID = filter.ID;
            return View("~/Areas/Finance/Views/ARR/TowerSAP/Detail.cshtml");
        }
        public async Task<IActionResult> ExportExcel()
        {
            try
            {
                var param = HttpContext.Request.Query["params"].ToString();
                var filter = Newtonsoft.Json.JsonConvert.DeserializeObject<vmTowerSAP>(Common.DecodeBTOA(param));

                var data = await _gridService.GetGrid(filter).ConfigureAwait(false);

                var columnMappings = new Dictionary<string, string>
                {
                    { "InvoiceStatus", "Invoice Status" },
                    { "InvoiceNumber", "Invoice Number" },
                    { "CompanyInvoice", "Company Invoice" },
                    { "CustomerInvoice", "Customer Invoice" },
                    { "PaidDate", "Paid Date" },
                    { "PaidAmount", "Paid Amount" },
                    { "DocumentType", "Document Type" },
                    { "Description", "Description" }
                };

                var dt = new DataTable();
                foreach (var col in columnMappings)
                    dt.Columns.Add(col.Value, typeof(string));

                foreach (var item in data)
                {
                    var row = dt.NewRow();
                    foreach (var col in columnMappings)
                    {
                        var prop = typeof(vmTowerSAP).GetProperty(col.Key);
                        string strValue = prop?.GetValue(item)?.ToString() ?? "";
                        row[col.Value] = strValue;
                    }
                    dt.Rows.Add(row);
                }

                await Common.ExportToExcel("Tower SAP", dt, HttpContext);
                return new EmptyResult();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = "Export Excel Failed", details = ex.Message });
            }
        }
    }
}
