using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.Web.Areas.Finance.Controllers.ARR.ARProcess
{
    [Area("Finance")]
    [SubArea("ARR")]
    public class ARProcessController : Controller
    {
        public ARProcessController()
        {
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Areas/Finance/Views/ARR/ARProcess/Index.cshtml");
        }
    }
}
