using Microsoft.AspNetCore.Mvc;

namespace ARSystem.Web.Controllers.RAS.StopAccrue
{
    public class ReactiveAccrueController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Views/RAS/StopAccrue/ReactiveAccrue.cshtml");
        }
        public IActionResult Request()
        {
            return View("~/Views/RAS/StopAccrue/Request.cshtml");
        }

        public IActionResult Update()
        {
            return View();
        }

        public IActionResult Detail(string ID)
        {
            return View();
        }
        public IActionResult Approval(string ID)
        {
            return View(); // Pakai partial View Detail _Details
        }


    }
}


