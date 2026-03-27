using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.FIN.StopAccrue;
using ARSystem.API.Finance.Middleware;
using ARSystem.Domain.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;


namespace ARSystem.API.Finance.Areas.ARR.Controllers.PenaltyKeterlambatan
{
    [Area("ARD")]
    [SubArea("PenaltyKeterlambatan")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class GridController(IvwFormulaPenaltyService IvwFormulaPenaltyService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtFormulaPenalty request)
        {
            return Ok(await IvwFormulaPenaltyService.GetDataForDataTablesAsync(request, req =>
            {
                Expression<Func<vwFormulaPenalty, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.CompanyID))
                {
                    customFilter = IvwFormulaPenaltyService.CombineFiltersHelper(
                        customFilter,
                        f => f.CompanyID == req.CompanyID
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.CustomerID))
                {
                    customFilter = IvwFormulaPenaltyService.CombineFiltersHelper(
                        customFilter,
                        f => f.CustomerID == req.CustomerID
                    )!;
                }

                //if (req.StatusID is not (null or 0))
                //{
                //    customFilter = IvwFormulaPenaltyService.CombineFiltersHelper(
                //        customFilter,
                //        f => f.StatusID == req.StatusID
                //    )!;
                //}

                return customFilter;
            }));
        }
    }
}
