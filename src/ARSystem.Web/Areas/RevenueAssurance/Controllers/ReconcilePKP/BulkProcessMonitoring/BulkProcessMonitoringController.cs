using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RestHelper;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Application.Services.Modules.RestHelper;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums.RevenueAssurance.ReconcilePKP;
using ARSystem.Domain.Models.ViewModels.ReconcilePKP.BulkProcessMonitoring;
using ARSystem.Web.Controllers;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using ARSystem.Web.ViewModels.RevenueAssurance.ReconcilePKP.BulkProcessMonitoring;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Data;
using System.Linq.Expressions;

namespace ARSystem.Web.Areas.RevenueAssurance.Controllers.ReconcilePKP.BulkProcessMonitoring
{
    [Area("RevenueAssurance")]
    [SubArea("ReconcilePKP")]
    public class BulkProcessMonitoringController : Controller
    {
        private readonly ImstRABulkTransactionDynamicColumnService _dynamicColumnService;
        public static class ActionTokens
        {
            public const string Index = "356487b1-da3f-49e1-a625-3722f27d813f";
        }

        public BulkProcessMonitoringController(IOptions<ApiModulesSettings> options,
            ImstRABulkTransactionDynamicColumnService dynamicColumnService
            )
        {
            _dynamicColumnService = dynamicColumnService;
        }

        public IActionResult Index()
        {
            return View("~/Areas/RevenueAssurance/Views/ReconcilePKP/BulkProcessMonitoring/Index.cshtml");
        }


        [HttpGet("Detail")]
        public async Task<IActionResult> Detail()
        {
            var param = HttpContext.Request.Query["params"].ToString();
            var filter = Newtonsoft.Json.JsonConvert.DeserializeObject<vmBulkProcessMonitoring>(Common.DecodeBTOA(param));

            var jsonBody = Newtonsoft.Json.JsonConvert.SerializeObject(filter);
            ViewBag.DataRow = jsonBody;

            var vm = new BulkProcessMonitoringViewModel();
            vm.RequestNumber = filter.RequestNumber;
            vm.RequestDateString = filter.RequestDateString;
            vm.StatusProcessName = filter.StatusProcessName;
            vm.LastDuration = filter.LastDuration;

            Expression<Func<mstRABulkTransactionDynamicColumn, bool>> customFilter = f => true;

            customFilter = _dynamicColumnService.CombineFiltersHelper(customFilter, f => f.mstRABulkTransactionModuleID == (int)Module.ReconcilePkp_UploadDataCustomer)!;
            customFilter = _dynamicColumnService.CombineFiltersHelper(customFilter, f => f.IsActive == true)!;
            customFilter = _dynamicColumnService.CombineFiltersHelper(customFilter, f => f.IsDisplay == true)!;

            var list = await _dynamicColumnService.GetListAsync(filter: customFilter, orderBy: o => o.OrderBy(o => o.SortOrder)).ConfigureAwait(false);
            vm.DynamicColumnsList = (List<mstRABulkTransactionDynamicColumn>?)list;

            return View("~/Areas/RevenueAssurance/Views/ReconcilePKP/BulkProcessMonitoring/Detail.cshtml", vm);
        }
    }
}
