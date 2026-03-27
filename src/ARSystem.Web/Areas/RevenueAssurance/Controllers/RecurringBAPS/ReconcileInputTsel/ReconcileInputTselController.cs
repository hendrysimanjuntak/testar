using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Application.Security;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.BADownTime;
using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using ARSystem.Web.Services.DocumentService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Data;

namespace ARSystem.Web.Areas.RevenueAssurance.Controllers.RecurringBAPS.ReconcileInputTsel
{
	[Area("RevenueAssurance")]
	[SubArea("NewBAPS")]
	public class ReconcileInputTselController : Controller
	{
		private readonly ApiModulesSettings _settings;
		public ReconcileInputTselController(IOptions<ApiModulesSettings> options)
		{
			_settings = options.Value;
		}

		//public static class ActionTokens
		//{
		//    public const string Index = "a555c086-03ee-4b46-b01e-cb7c2f914c58";
		//}


		[HttpGet("")]
		public IActionResult Index()
		{
            //return View("~/Views/recurringbaps/reconcileinputtsel/index.cshtml");
            return View("~/Areas/RevenueAssurance/Views/RevenueSystem/DataCorrective/Index.cshtml");
        }

        public IActionResult CreateReconcile()
		{
			return View("~/Areas/RevenueAssurance/Views/RecurringBAPS/ReconcileInputTsel/RequestReconcile.cshtml");
        }

        public async Task<IActionResult> DownloadTemplate()
        {
            try
            {
                var dt = new DataTable();

                dt.Columns.Add("SONumber", typeof(string));
                dt.Columns.Add("BAPSType", typeof(string));
                dt.Columns.Add("Siro", typeof(string));
                dt.Columns.Add("Term", typeof(string));
                dt.Columns.Add("DocumentNumber", typeof(string));

                dt.Columns.Add("StartInvoiceDate", typeof(DateOnly));
                dt.Columns.Add("EndInvoiceDate", typeof(DateOnly));
                dt.Columns.Add("StartLeaseDate", typeof(DateOnly));
                dt.Columns.Add("EndtLeaseDate", typeof(DateOnly));

                dt.Columns.Add("BaseLeasePrice", typeof(decimal));
                dt.Columns.Add("ServicePrice", typeof(decimal));
                dt.Columns.Add("InflationAmount", typeof(decimal));
                dt.Columns.Add("AdditionalAmount", typeof(decimal));
                dt.Columns.Add("DeductionAmount", typeof(decimal));
                dt.Columns.Add("PenaltyAmount", typeof(decimal));
                dt.Columns.Add("TotalAmount", typeof(decimal));

                dt.Columns.Add("CompanyInvoice", typeof(string));
                dt.Columns.Add("SiteIDCustomer", typeof(string));
                dt.Columns.Add("SiteNameCustomer", typeof(string));

                var row = dt.NewRow();
                row["SONumber"] = "0xxxxxxxxxxx1";
                row["BAPSType"] = "TOWER";
                row["Siro"] = "0";
                row["Term"] = "0";
                row["DocumentNumber"] = "xxxxx";
                row["StartInvoiceDate"] = DateOnly.FromDateTime(DateTime.Today);
                row["EndInvoiceDate"] = DateOnly.FromDateTime(DateTime.Today);
                row["StartLeaseDate"] = DateOnly.FromDateTime(DateTime.Today);
                row["EndtLeaseDate"] = DateOnly.FromDateTime(DateTime.Today);


                row["BaseLeasePrice"] = 1500000m;
                row["ServicePrice"] = 1500000m;
                row["InflationAmount"] = 1500000m;
                row["AdditionalAmount"] = 1500000m;
                row["DeductionAmount"] = 1500000m;
                row["PenaltyAmount"] = 1500000m;
                row["TotalAmount"] = 1500000m;

                row["CompanyInvoice"] = "TB";
                row["SiteIDCustomer"] = "xxxxx";
                row["SiteNameCustomer"] = "xxxxx";


                dt.Rows.Add(row);

                await Common.ExportToExcel(
                    "TemplateUploadReconcileTSEL",
                    dt,
                    HttpContext
                );

                return new EmptyResult();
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