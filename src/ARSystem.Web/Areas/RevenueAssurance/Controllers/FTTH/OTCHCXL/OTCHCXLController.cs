using ARSystem.Application.Interfaces.Modules.RestHelper;
using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ARSystem.Web.Areas.RevenueAssurance.Controllers.FTTH.OTCHCXL
{
    [Area("RevenueAssurance")]
    [SubArea("FTTH")]
    public class OTCHCXLController : Controller
    {
        private readonly ApiModulesSettings _settings;
        private readonly IRestHelperService _IRestHelperService;
        public OTCHCXLController(IOptions<ApiModulesSettings> options, IRestHelperService IRestHelperService)
        {
            _settings = options.Value;
            _IRestHelperService = IRestHelperService;
        }

        public IActionResult Index()
        {
            return View("~/Areas/RevenueAssurance/Views/FTTH/OTCHCXL/Index.cshtml");
        }

        [HttpGet("DetailPO")]
        public IActionResult DetailPO(string param)
        {
            if (string.IsNullOrWhiteSpace(param))
            {
                return RedirectToAction("Index");
            }

            ViewBag.Param = param;
            ViewBag.Title = "Detail PO OTC XL";
            ViewBag.Subtitle = "This menu allows you to reupload Document PO and adjust Total Amount only";

            return View("~/Areas/RevenueAssurance/Views/FTTH/OTCHCXL/Detail.cshtml");
        }


        [HttpGet("AddPO")]
        public IActionResult AddPO()
        {
            return View("~/Areas/RevenueAssurance/Views/FTTH/OTCHCXL/CreateNewPO.cshtml");
        }
    }
}
