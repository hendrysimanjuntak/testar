using ARSystem.API.Dashboard.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.Dashboard.PenaltyOperator;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;


namespace ARSystem.API.Dashboard.Areas.Finance.Controllers.ARD
{
    [Area("Dashboard")]
    [SubArea("ARD")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class GridController(IvwPenaltyOperatorService IvwPenaltyOperatorService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtGridPenaltyOperator request)
        {
            try
            {
                return Ok(await IvwPenaltyOperatorService.GetDataForDataTablesAsync(request, req =>
                {
                    Expression<Func<vwPenaltyOperator, bool>> customFilter = f => true;

                    if (!string.IsNullOrWhiteSpace(req.OperatorID))
                    {
                        customFilter = IvwPenaltyOperatorService.CombineFiltersHelper(
                            customFilter,
                            f => f.OperatorID == req.OperatorID
                        )!;
                    }

                    //if (req.Year > 0)
                    //{
                    //    customFilter = IvwPenaltyOperatorService.CombineFiltersHelper(
                    //        customFilter,
                    //        f => f.Year == req.Year
                    //    )!;
                    //}
                    return customFilter;
                }));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
    }


    //public class GridController(IvwBADownTimeService IvwBADownTimeService) : ControllerBase
    //{
    //    [HttpPost]
    //    public async Task<IActionResult> GetGrid([FromBody] dtBADownTimeRequest request)
    //    {
    //        try
    //        {
    //            return Ok(await IvwBADownTimeService.GetDataForDataTablesAsync(request, req =>
    //            {
    //                Expression<Func<vwBADownTime, bool>> customFilter = f => true;

    //                if (!string.IsNullOrWhiteSpace(req.OperatorID))
    //                {
    //                    customFilter = IvwBADownTimeService.CombineFiltersHelper(
    //                        customFilter,
    //                        f => f.OperatorID == req.OperatorID
    //                    )!;
    //                }

    //                //if (req.Year > 0)
    //                //{
    //                //    customFilter = IvwPenaltyOperatorService.CombineFiltersHelper(
    //                //        customFilter,
    //                //        f => f.Year == req.Year
    //                //    )!;
    //                //}
    //                return customFilter;
    //            }));
    //        }
    //        catch (Exception ex)
    //        {
    //            return StatusCode(500, $"Internal Server Error: {ex.Message}");
    //        }
    //    }
    //}
}
