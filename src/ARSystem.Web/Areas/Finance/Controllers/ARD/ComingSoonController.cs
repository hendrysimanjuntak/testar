using ARSystem.Application.Interfaces;
using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.Web.Areas.Finance.Controllers.ARD
{
    [Area("Finance")]
    [SubArea("ARD")]
    public class ComingSoonController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Views/badowntime/comingsoon.cshtml");
        }

        public IActionResult Approval(string ID)
        {
            return View("~/Views/badowntime/ApprovalBADowntime.cshtml");
        }
    }
}
