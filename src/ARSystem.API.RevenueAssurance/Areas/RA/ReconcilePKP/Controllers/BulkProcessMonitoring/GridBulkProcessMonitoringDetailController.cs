using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums.RevenueAssurance.ReconcilePKP;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.ReconcilePKP.BulkProcessMonitoring;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Linq.Expressions;
using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.Build.Framework;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;

namespace ARSystem.API.RevenueAssurance.Areas.RA.ReconcilePKP.Controllers.BulkProcessMonitoring
{
    [Area("RA")]
    [SubArea("ReconcilePKP")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class GridBulkProcessMonitoringDetailController(IvwRABulkTransactionReconcilePKPDetailService _IvwRABulkTransactionReconcilePKPDetailService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtBulkProcessMonitoring filter)
        {
            Expression<Func<vwRABulkTransactionReconcilePKPDetail, bool>> customFilter = f => true;
            customFilter = _IvwRABulkTransactionReconcilePKPDetailService.CombineFiltersHelper(customFilter, f => f.trxHeaderID == filter.trxBulkTransactionID)!;
            if (filter.IsValid != null)
            {
                customFilter = _IvwRABulkTransactionReconcilePKPDetailService.CombineFiltersHelper(customFilter, f => f.IsValid == filter.IsValid)!;
            }
            var result = await _IvwRABulkTransactionReconcilePKPDetailService.GetDataForDataTablesAsync(filter, fil => customFilter).ConfigureAwait(false);
            return Ok(result);
        }

        #region Private
        private DateTime pToSqlDateTime(string date)
        {
            var result = DateTime.ParseExact(date, "dd-MM-yyyy", CultureInfo.InvariantCulture);
            return result;
        }
        #endregion
    }
}
