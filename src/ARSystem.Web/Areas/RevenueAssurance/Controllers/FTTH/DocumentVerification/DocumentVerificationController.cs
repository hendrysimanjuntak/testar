using ARSystem.Application.Interfaces.Modules.RestHelper;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.DocumentVerification;
using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ARSystem.Web.Areas.RevenueAssurance.Controllers.FTTH.DocumentVerification
{
    [Area("RevenueAssurance")]
    [SubArea("FTTH")]
    public class DocumentVerificationController : Controller
    {
        private readonly ApiModulesSettings _settings;
        private readonly IRestHelperService _IRestHelperService;
        private readonly IDocumentVerificationService _Docservice;
        public DocumentVerificationController(IOptions<ApiModulesSettings> options, IRestHelperService IRestHelperService, IDocumentVerificationService Docservice)
        {
            _settings = options.Value;
            _IRestHelperService = IRestHelperService;
            _Docservice = Docservice;
        }

        public IActionResult Index()
        {
            return View("~/Areas/RevenueAssurance/Views/FTTH/DocumentVerification/Index.cshtml");
        }

        [HttpGet("Detail")]
        public IActionResult Detail(string param, string type)
        {
            ViewBag.Type = type;
            ViewBag.Title = "Document Verification";
            if (type == "approved")
                ViewBag.Subtitle = "All documents have been verified.";
            else if (type == "waiting")
                ViewBag.Subtitle = "Please review and confirm the documents.";
            return View("~/Areas/RevenueAssurance/Views/FTTH/DocumentVerification/Detail.cshtml");
        }

        [HttpGet("DownloadTemplateSONumber")]
        public async Task<IActionResult> DownloadTemplateSONumber()
        {
            var file = await _Docservice.DownloadTemplate();
            return File(file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Template_DocumentVerification.xlsx");
        }
    }
}
