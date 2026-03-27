using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums.RevenueAssurance.ReconcilePKP;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.ReconcilePKP.BulkProcessMonitoring;
using ARSystem.Domain.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Framework;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Linq.Expressions;

namespace ARSystem.API.RevenueAssurance.Areas.RA.ReconcilePKP.Controllers.BulkProcessMonitoring
{
    [Area("RA")]
    [SubArea("ReconcilePKP")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class GridBulkProcessMonitoringController(IvwRABulkTransactionService _IvwRABulkTransactionService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtBulkProcessMonitoring filter)
        {
            var start = pToSqlDateTime(filter.DateFromString);
            var end = pToSqlDateTime(filter.DateToString);

            Expression<Func<vwRABulkTransaction, bool>> customFilter = f => true;
            customFilter = _IvwRABulkTransactionService.CombineFiltersHelper(customFilter, f => f.CreatedDate.Date <= end && f.CreatedDate.Date >= start || f.CreatedDate <= end && f.CreatedDate >= start)!;
            var dtResult = await _IvwRABulkTransactionService.GetDataForDataTablesAsync(filter, fil => customFilter).ConfigureAwait(false);
            return Ok(dtResult);
        }

        [HttpPost("single/total")]
        public async Task<IActionResult> TotalCount([FromBody] dtBulkProcessMonitoring filter)
        {
            var start = pToSqlDateTime(filter.DateFromString);
            var end = pToSqlDateTime(filter.DateToString);

            Expression<Func<vwRABulkTransaction, bool>> customFilter = f => true;
            customFilter = _IvwRABulkTransactionService.CombineFiltersHelper(customFilter, f => f.CreatedDate.Date <= end && f.CreatedDate.Date >= start || f.CreatedDate <= end && f.CreatedDate >= start )!;
            var list = await _IvwRABulkTransactionService.GetListAsync(filter: customFilter).ConfigureAwait(false);

            var totalRequest = list.Where(x => !string.IsNullOrWhiteSpace(x.RequestNumber)).Select(x => x.RequestNumber.Trim()).Distinct().Count();
            var totalEnqueued = list.Where(x => x.StatusProcessID == (int)StatusProcess.Enqueued && !string.IsNullOrWhiteSpace(x.RequestNumber)).Select(x => x.RequestNumber.Trim()).Distinct().Count();
            var totalProcessing = list.Where(x => x.StatusProcessID == (int)StatusProcess.Processing && !string.IsNullOrWhiteSpace(x.RequestNumber)).Select(x => x.RequestNumber.Trim()).Distinct().Count();
            var totalSucceeded = list.Where(x => x.StatusProcessID == (int)StatusProcess.Succeeded & !string.IsNullOrWhiteSpace(x.RequestNumber)).Select(x => x.RequestNumber.Trim()).Distinct().Count();
            var totalFailed = list.Where(x => x.StatusProcessID == (int)StatusProcess.Failed && !string.IsNullOrWhiteSpace(x.RequestNumber)).Select(x => x.RequestNumber.Trim()).Distinct().Count();

            return Ok(new
            {
                totalRequest = totalRequest,
                totalEnqueued = totalEnqueued,
                totalProcessing = totalProcessing,
                totalSucceeded = totalSucceeded,
                totalFailed = totalFailed,
            });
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
