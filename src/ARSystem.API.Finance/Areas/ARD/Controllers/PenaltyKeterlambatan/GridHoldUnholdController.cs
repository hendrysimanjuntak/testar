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
    [SubArea("PenaltyKeterlambatan")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class GridHoldUnholdController(IvwHoldUnholdPenaltyService IvwHoldUnholdPenaltyService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtHoldUnhold request)
        {
            return Ok(await IvwHoldUnholdPenaltyService.GetDataForDataTablesAsync(request, req =>
            {
                Expression<Func<vwHoldUnholdPenalty, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.CompanyID))
                {
                    customFilter = IvwHoldUnholdPenaltyService.CombineFiltersHelper(
                        customFilter,
                        f => f.CompanyID == req.CompanyID
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.InvNo))
                {
                    customFilter = IvwHoldUnholdPenaltyService.CombineFiltersHelper(
                        customFilter,
                        f => f.InvNo == req.InvNo
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.CustomerID))
                {
                    customFilter = IvwHoldUnholdPenaltyService.CombineFiltersHelper(
                        customFilter,
                        f => f.CustomerID == req.CustomerID
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.StatusID))
                {
                    customFilter = IvwHoldUnholdPenaltyService.CombineFiltersHelper(
                        customFilter,
                        f => f.StatusID == req.StatusID
                    )!;
                }

                return customFilter;
            }));
        }
    }
}
