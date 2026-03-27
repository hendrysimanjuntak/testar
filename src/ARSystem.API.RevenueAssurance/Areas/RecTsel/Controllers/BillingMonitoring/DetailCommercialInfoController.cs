using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Domain.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.BillingMonitoring;
using ARSystem.Domain.Models.ViewModels.Dashboard.FTTH;


namespace ARSystem.API.RevenueAssurance.Areas.RecTsel.Controllers.BillingMonitoring
{
    [Area("RecTsel")]
    [SubArea("BillingMonitoring")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class DetailCommercialInfoController(IvwRABillingMonitoringCommercialInfoService _IvwRABillingMonitoringCommercialInfoService) : ControllerBase
    {
        [HttpPost("grid")]
        public async Task<IActionResult> GetGrid([FromBody] dtBillingMonitoring filter)
        {

            return Ok(await _IvwRABillingMonitoringCommercialInfoService.GetDataForDataTablesAsync(filter, fil =>
            {
                Expression<Func<vwRABillingMonitoringCommercialInfo, bool>> customFilter = f => true;

                //if (!string.IsNullOrWhiteSpace(fil.BAPSID.ToString()))
                //{
                //    customFilter = _IvwRABillingMonitoringCommercialInfoService.CombineFiltersHelper(
                //        customFilter,
                //        f => f.BAPSID == fil.BAPSID
                //    )!;
                //}

                if (!string.IsNullOrWhiteSpace(fil.SONumber))
                {
                    customFilter = _IvwRABillingMonitoringCommercialInfoService.CombineFiltersHelper(
                        customFilter,
                        f => f.SONumber == fil.SONumber
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(fil.BAPSTypeID.ToString()))
                {
                    customFilter = _IvwRABillingMonitoringCommercialInfoService.CombineFiltersHelper(
                        customFilter,
                        f => f.BAPSTypeID == fil.BAPSTypeID
                    )!;
                }
                return customFilter;
            }));
        }
    }
}
