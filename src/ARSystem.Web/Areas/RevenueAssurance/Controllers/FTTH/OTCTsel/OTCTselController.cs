using ARSystem.Application.Interfaces.Modules.RestHelper;
using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ARSystem.Web.Areas.RevenueAssurance.Controllers.FTTH.OTCTsel
{
    [Area("RevenueAssurance")]
    [SubArea("FTTH")]
    public class OTCTselController : Controller
    {
        private readonly ApiModulesSettings _settings;
        private readonly IRestHelperService _IRestHelperService;
        public OTCTselController(IOptions<ApiModulesSettings> options, IRestHelperService IRestHelperService)
        {
            _settings = options.Value;
            _IRestHelperService = IRestHelperService;
        }

        public IActionResult Index()
        {
            return View("~/Areas/RevenueAssurance/Views/FTTH/OTCTsel/Index.cshtml");
        }

        [HttpGet("Detail")]
        public IActionResult Detail(string requestNumber, string mode)
        {
            if (string.IsNullOrEmpty(requestNumber))
                return RedirectToAction("Index");

            ViewBag.RequestNumber = requestNumber;
            ViewBag.Mode = (mode ?? "view").ToLower();

            return View("~/Areas/RevenueAssurance/Views/FTTH/OTCTsel/Detail.cshtml");
        }


        [HttpGet("CreateRecon")]
        public IActionResult CreateRecon()
        {
            return View("~/Areas/RevenueAssurance/Views/FTTH/OTCTsel/CreateRecon.cshtml");
        }

        [HttpGet("DetailValidate")]
        public IActionResult DetailValidate()
        {
            return View("~/Areas/RevenueAssurance/Views/FTTH/OTCTsel/DetailValidate.cshtml");
        }
    }
}