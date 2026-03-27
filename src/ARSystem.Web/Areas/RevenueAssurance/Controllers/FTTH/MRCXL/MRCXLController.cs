using ARSystem.Application.Interfaces.Modules.RestHelper;
using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ARSystem.Web.Areas.RevenueAssurance.Controllers.FTTH.MRCXL
{
    [Area("RevenueAssurance")]
    [SubArea("FTTH")]
    public class MRCXLController : Controller
    {
        private readonly ApiModulesSettings _settings;
        private readonly IRestHelperService _IRestHelperService;
        public MRCXLController(IOptions<ApiModulesSettings> options, IRestHelperService IRestHelperService)
        {
            _settings = options.Value;
            _IRestHelperService = IRestHelperService;
        }

        public IActionResult Index()
        {
            return View("~/Areas/RevenueAssurance/Views/FTTH/MRCXL/Index.cshtml");
        }

        [HttpGet("Detail")]
        public IActionResult Detail(string type)
        {
            ViewBag.Type = type;
            if (type == "rejected")
            {
                ViewBag.Title = "MRC Rejected";
                ViewBag.Subtitle = "This menu allows you to reupload Attachment and adjust Total Amount only";
            }
            else if (type == "create")
            {
                ViewBag.Title = "Create MRC";
                ViewBag.Subtitle = "Please fill the necessary information before submit";
            }
            else if (type == "waiting")
            {
                ViewBag.Title = "MRC Created";
                ViewBag.Subtitle = "You can view submission information in the menu";
            }
            return View("~/Areas/RevenueAssurance/Views/FTTH/MRCXL/Detail.cshtml");
        }
    }
}