using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ARSystem.Web.Areas.RevenueAssurance.Controllers.NewBAPS.BAPSValidationBulky
{
    [Area("RevenueAssurance")]
    [SubArea("NewBAPS")]
    public class BAPSValidationBulkyController : Controller
    {
        public BAPSValidationBulkyController(IOptions<ApiModulesSettings> options)
        {
        }
        public IActionResult Index()
        {
            return View("~/Areas/RevenueAssurance/Views/NewBAPS/BAPSValidationBulky/Index.cshtml");
        }

        public IActionResult CreateBAPS()
        {
            return View("~/Areas/RevenueAssurance/Views/NewBAPS/BAPSValidationBulky/CreateBAPS.cshtml");
        }
    }
}
