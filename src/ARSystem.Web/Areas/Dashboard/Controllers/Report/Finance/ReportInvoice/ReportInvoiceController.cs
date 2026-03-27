using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.Web.Areas.Dashboard.Controllers.Report.Finance.ReportInvoice
{
    [Area("Dashboard")]
    [SubArea("Report")]
    public class ReportInvoiceController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Areas/Dashboard/Views/Report/Finance/ReportInvoice/Index.cshtml");
        }
    }
}
