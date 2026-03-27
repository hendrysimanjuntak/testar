using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.FIN.StopAccrue;
using ARSystem.Domain.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace ARSystem.API.Master.Controllers.TBIGSYSDB01.TBGARSystem
{
    [Route("api/[controller]")]
    [ApiController]
    public class vwReactiveStopAccrueController(IvwReactiveStopAccrueService _IvwReactiveStopAccrueService) : GeneralController<IvwReactiveStopAccrueService, vwReactiveStopAccrue>(_IvwReactiveStopAccrueService)
    {
        [HttpPost("grid")]
        public async Task<IActionResult> GetGrid([FromBody] dtReactiveStopAccrueRequest request)
        {
            Expression<Func<vwReactiveStopAccrue, bool>> customFilter = f => true;

            if (!string.IsNullOrWhiteSpace(request.RequestNumber))
            {
                customFilter = _IvwReactiveStopAccrueService.CombineFiltersHelper(customFilter,f => f.RequestNumber == request.RequestNumber)!;
            }
            if (request.StatusID != null && request.StatusID != 0)
            {
                customFilter = _IvwReactiveStopAccrueService.CombineFiltersHelper(customFilter, f => f.StatusID == request.StatusID)!;
            }
            return Ok(await ExecuteGrid(request, filter => customFilter));
        }
    }
}
