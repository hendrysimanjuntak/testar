using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.Web.Areas.Finance.Controllers.ARD
{
    [Area("Finance")]
    [SubArea("ARD")]
    public class CreateInvoiceController : Controller
    {
        public static class ActionTokens
        {
            public const string Index = "a7e31503-7f98-4da2-b861-63d028040e31";
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Areas/Finance/Views/ARD/CreateInvoice/Index.cshtml");
        }
    }
}
