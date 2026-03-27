using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.API.RevenueAssurance.Middleware;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.BillingMonitoring;
using Microsoft.Extensions.Options;

namespace ARSystem.API.RevenueAssurance.Areas.RecTsel.Controllers.BillingMonitoring
{
    [Area("RecTsel")]
    [SubArea("BillingMonitoring")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class GridController(IvwRABillingMonitoringService _IvwRABillingMonitoringService) : ControllerBase
    {

        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtBillingMonitoring filter)
        {

            return Ok(await _IvwRABillingMonitoringService.GetDataForDataTablesAsync(filter, fil =>
            {
                Expression<Func<vwRABillingMonitoring, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(fil.CompanyID))
                {
                    customFilter = _IvwRABillingMonitoringService.CombineFiltersHelper(
                        customFilter,
                        f => f.CompanyInvoiceId == fil.CompanyID
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(fil.CustomerID))
                {
                    customFilter = _IvwRABillingMonitoringService.CombineFiltersHelper(
                        customFilter,
                        f => f.CustomerID == fil.CustomerID
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(fil.ProductTypeID.ToString()))
                {
                    customFilter = _IvwRABillingMonitoringService.CombineFiltersHelper(
                        customFilter,
                        f => f.ProductTypeID == fil.ProductTypeID
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(fil.RegionID.ToString()))
                {
                    customFilter = _IvwRABillingMonitoringService.CombineFiltersHelper(
                        customFilter,
                        f => f.RegionID == fil.RegionID
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(fil.SONumber))
                {
                    customFilter = _IvwRABillingMonitoringService.CombineFiltersHelper(
                        customFilter,
                        f => f.SONumber == fil.SONumber
                    )!;
                }
                return customFilter;
            }));
        }
    }
}
