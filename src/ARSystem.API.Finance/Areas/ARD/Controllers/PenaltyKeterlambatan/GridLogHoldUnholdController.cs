using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.FIN.StopAccrue;
//using ARSystem.API.Fin.Middleware;
using ARSystem.API.Finance.Middleware;
using ARSystem.Domain.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ARSystem.API.Fin.Controllers;

using System.Linq.Expressions;


namespace ARSystem.API.Fin.Areas.ARD.Controllers.BADownTime
{
    [Area("ARD")]
    [SubArea("PenaltyKeterlambatan")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class GridLogHoldUnholdController(IvwLogHoldUnholdService vwLogHoldUnholdService) : ControllerBase
    {
        [HttpGet("{trxHoldUndolID}")]
        public async Task<IActionResult> GetBytrxHoldUndolID(int trxHoldUndolID)
        {
            return Ok(await vwLogHoldUnholdService.GetListAsync(filter: f => f.trxHoldUndolID == trxHoldUndolID, orderBy: o => o.OrderByDescending(o => o.CreatedDate)).ConfigureAwait(false));
        }
    }
}
