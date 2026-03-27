using ARSystem.API.TaxAcct.Controllers;
using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.FIN.StopAccrue;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using System.Xml;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.StopAccrue
{
    [Area("RAS")]
    [SubArea("StopAccrue")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridThresholdController(IvwStopAccrueThresholdService vwStopAccrueThresholdService) : GeneralController<IvwStopAccrueThresholdService, vwStopAccrueThreshold>(vwStopAccrueThresholdService)
    {
        public static class ActionTokens
        {
            public const string GridThreshold = "41a16220-2f60-488a-b650-1c3eefcd208b";
        }

        [HttpPost("grid")]
        public async Task<IActionResult> GridThreshold([FromBody] dtStopAccrueThresholdRequest request)
        {
            Expression<Func<vwStopAccrueThreshold, bool>>? customFilter = null;

            if (request.Status != null)
            {
                customFilter = vwStopAccrueThresholdService.CombineFiltersHelper(customFilter,
                                f => f.IsActive == request.Status);
            }
            if (!string.IsNullOrWhiteSpace(request.Directorate))
            {
                customFilter = vwStopAccrueThresholdService.CombineFiltersHelper(customFilter,
                                f => f.Directorate!.Contains(request.Directorate));
            }
            if (request.PeriodYear != null && request.PeriodYear != 0)
            {
                customFilter = vwStopAccrueThresholdService.CombineFiltersHelper(customFilter,
                                f => f.PeriodYear == request.PeriodYear);
            }

            Func<IQueryable<vwStopAccrueThreshold>, IOrderedQueryable<vwStopAccrueThreshold>> orderBy =
                q => q.OrderByDescending(o => o.CreatedDate);

            return Ok(await vwStopAccrueThresholdService.GetListAsync(customFilter, orderBy));
        }


    }
}
