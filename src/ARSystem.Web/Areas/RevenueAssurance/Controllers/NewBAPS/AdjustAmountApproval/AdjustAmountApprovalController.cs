using ARSystem.Application.Interfaces;
using ARSystem.Web.Controllers;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ARSystem.Web.Areas.RevenueAssurance.Controllers.NewBAPS.AdjustAmountApproval
{
    [Area("RevenueAssurance")]
    [SubArea("NewBAPS")]
    public class AdjustAmountApprovalController : Controller
    {
        public AdjustAmountApprovalController(IRedisCacheService redisCacheService, IOptions<ApiModulesSettings> options)
        {
        }
        public IActionResult Index()
        {
            return View("~/Areas/RevenueAssurance/Views/NewBAPS/AdjustAmountApproval/Index.cshtml");
        }
    }
}
