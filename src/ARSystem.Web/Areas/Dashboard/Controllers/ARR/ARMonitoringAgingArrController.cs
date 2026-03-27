using ARSystem.Application.Interfaces;
using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.Web.Areas.Finance.Controllers.ARD
{
    [Area("Dashboard")]
    [SubArea("ARR")]
    public class ARMonitoringAgingArrController : Controller
    {
        public IActionResult ComingSoon()
        {
            return View("~/Views/badowntime/comingsoon.cshtml");
        }

        public IActionResult Approval(string ID)
        {
            return View("~/Views/badowntime/ApprovalBADowntime.cshtml");
        }
    }
}
