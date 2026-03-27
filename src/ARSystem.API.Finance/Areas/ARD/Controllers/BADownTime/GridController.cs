using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.FIN.StopAccrue;
using ARSystem.API.Finance.Middleware;
using ARSystem.Domain.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
//using ARSystem.API.Fin.Controllers;
using System.Linq.Expressions;


namespace ARSystem.API.Finance.Areas.ARD.Controllers.BADownTime
{
    [Area("ARD")]
    [SubArea("BADownTime")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class GridController(IvwBADownTimeService IvwBADownTimeService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtBADownTimeRequest request)
        {
            return Ok(await IvwBADownTimeService.GetDataForDataTablesAsync(request, req =>
            {
                Expression<Func<vwBADownTime, bool>> customFilter = f => true;

                //if (!string.IsNullOrWhiteSpace(req.CompanyID))
                //{
                //    customFilter = IvwBADownTimeService.CombineFiltersHelper(
                //        customFilter,
                //        f => f.CompanyID == req.CompanyID
                //    )!;
                //}

                if (req.StartDate.HasValue && req.EndDate.HasValue)
                {
                    customFilter = IvwBADownTimeService.CombineFiltersHelper(
                        customFilter,
                        f => f.PenaltyPeriod >= req.StartDate && f.PenaltyPeriod <= req.EndDate
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.RequestNumber))
                {
                    customFilter = IvwBADownTimeService.CombineFiltersHelper(
                        customFilter,
                        f => f.RequestNumber == req.RequestNumber
                    )!;
                }

                //if (!string.IsNullOrWhiteSpace(req.OperatorID))
                //{
                //    customFilter = IvwBADownTimeService.CombineFiltersHelper(
                //        customFilter,
                //        f => f.OperatorID == req.OperatorID
                //    )!;
                //}

                if (req.StatusID is not (null or 0))
                {
                    customFilter = IvwBADownTimeService.CombineFiltersHelper(
                        customFilter,
                        f => f.StatusID == req.StatusID
                    )!;
                }

                return customFilter;
            }));
        }
    }
}
