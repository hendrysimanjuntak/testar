using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.FIN.StopAccrue;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using ARSystem.API.Dashboard.Middleware;
using ARSystem.Domain.Models.Datatables.Dashboard.PenaltyDeduction;
using Azure;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.Dashboard.ARD;

namespace ARSystem.API.Dashboard.Areas.Finance.Controllers.ARD
{
    [ApiController]
    [Area("Dashboard")]
    [SubArea("ARD")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DetailController(IvwDetailPenaltyDeductionService _ivwDetailPenaltyDeductionService) : ControllerBase
    {
        [HttpGet("{StatusID}")]
        public async Task<IActionResult> GetClusterList(int StatusID)
        {
            return Ok(await _ivwDetailPenaltyDeductionService.GetListAsync(filter: f => f.StatusID == StatusID, orderBy: o => o.OrderByDescending(o => o.CreatedDate)).ConfigureAwait(false));
        }

    }


}
