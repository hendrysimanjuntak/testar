using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.API.Finance.Middleware;
using Microsoft.AspNetCore.Mvc;
using ARSystem.API.Fin.Controllers;
using ARSystem.Domain.Models.Datatables.FIN.StopAccrue;
using System.Linq.Expressions;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.BADownTime
{
    [Area("ARD")]
    [SubArea("BADownTime")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]


    public class bADInvoiceController(IvwInvBADownTimeService IvwInvBADownTimeService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtBADownTimeRequest request)
        {
            return Ok(await IvwInvBADownTimeService.GetDataForDataTablesAsync(request, req =>
            {
                Expression<Func<vwInvBADownTime, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.CompanyID))
                {
                    customFilter = IvwInvBADownTimeService.CombineFiltersHelper(
                        customFilter,
                        f => f.CompanyID == req.CompanyID
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.OperatorID))
                {
                    customFilter = IvwInvBADownTimeService.CombineFiltersHelper(
                        customFilter,
                        f => f.OperatorID == req.OperatorID
                    )!;
                }
                return customFilter;
            }));
        }
    }
}
