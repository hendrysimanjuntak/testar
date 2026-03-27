using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums.RevenueAssurance.ReconcilePKP;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.ReconcilePKP.BulkProcessMonitoring;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.ReconcilePKP.RTIPKP;
using ARSystem.Domain.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Framework;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Linq.Expressions;

namespace ARSystem.API.RevenueAssurance.Areas.RA.ReconcilePKP.Controllers.RTIPKP
{
    [Area("RA")]
    [SubArea("ReconcilePKP")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class GridReconcilePKPNewController(IvwRAReconcilePKPNewService _IvwRAReconcilePKPNewService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtRTIPKP filter)
        {
            Expression<Func<vwRAReconcilePKPNew, bool>> customFilter = f => true;
            if (filter.ReconcileNumber != null)
            {
                customFilter = _IvwRAReconcilePKPNewService.CombineFiltersHelper(customFilter, f => f.ReconcileNumber == filter.ReconcileNumber)!;
            }
            var dtResult = await _IvwRAReconcilePKPNewService.GetDataForDataTablesAsync(filter, fil => customFilter).ConfigureAwait(false);
            return Ok(dtResult);
        }
    }
}
