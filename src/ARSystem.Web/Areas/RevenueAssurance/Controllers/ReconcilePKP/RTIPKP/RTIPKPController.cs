using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RestHelper;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Application.Services.Modules.RestHelper;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums.RevenueAssurance.ReconcilePKP;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.BillingMonitoring;
using ARSystem.Domain.Models.ViewModels.ReconcilePKP.BulkProcessMonitoring;
using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using ARSystem.Web.ViewModels.RevenueAssurance.ReconcilePKP.BulkProcessMonitoring;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Options;
using SecureAccessServiceReference;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Linq.Expressions;
using System.Web;

namespace ARSystem.Web.Areas.RevenueAssurance.Controllers.ReconcilePKP.RTIPKP
{
    [Area("RevenueAssurance")]
    [SubArea("ReconcilePKP")]
    public class RTIPKPController : Controller
    {
        public static class ActionTokens
        {
            public const string Index = "837cd2c7-9a68-459f-b4c7-41b2b7887554";
        }

        public RTIPKPController(IOptions<ApiModulesSettings> options)
        {

        }

        public IActionResult Index()
        {
            return View("~/Areas/RevenueAssurance/Views/ReconcilePKP/RTIPKP/Index.cshtml");
        }

        [HttpGet("Wizard")]
        public async Task<IActionResult> Wizard()
        {
            return View("~/Areas/RevenueAssurance/Views/ReconcilePKP/RTIPKP/Wizard.cshtml");
        }

    }
}
