using ARSystem.Application.Interfaces.Modules.RestHelper;
using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ARSystem.Web.Areas.Finance.Controllers.ARD
{
    [Area("RevenueAssurance")]
    [SubArea("FTTH")]
    public class ReconcileTelkomController : Controller
    {
        private readonly ApiModulesSettings _settings;
        private readonly IRestHelperService _IRestHelperService;
        public ReconcileTelkomController(IOptions<ApiModulesSettings> options, IRestHelperService IRestHelperService)
        {
            _settings = options.Value;
            _IRestHelperService = IRestHelperService;
        }

        public IActionResult Index()
        {
            return View("~/Areas/RevenueAssurance/Views/FTTH/ReconcileTelkom/Index.cshtml");
        }

        [HttpGet("Detail")]
        public IActionResult Detail(string type)
        {
            ViewBag.Type = type;
            if (type == "Rejected")
            {
                ViewBag.Title = "Recon Rejected";
                ViewBag.Subtitle = "This menu allows you to reupload Attachment and adjust Total Amount only";
            }
            else if (type == "Created")
            {
                ViewBag.Title = "Recon Created";
                ViewBag.Subtitle = "You can view submission information in the menu";
            }
            return View("~/Areas/RevenueAssurance/Views/FTTH/ReconcileTelkom/Detail.cshtml");
        }

        [HttpGet("CreateRecon")]
        public IActionResult CreateRecon()
        {
            return View("~/Areas/RevenueAssurance/Views/FTTH/ReconcileTelkom/CreateNewRecon.cshtml");
        }
    }
}