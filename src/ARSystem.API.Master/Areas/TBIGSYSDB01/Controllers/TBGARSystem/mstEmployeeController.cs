using ARSystem.API.Master.Controllers;
using ARSystem.API.Master.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using System.Text;

namespace ARSystem.API.Master.Areas.TBIGSYSDB01.Controllers.TBGARSystem
{
    [ApiController]
    [Area("TBIGSYSDB01")]
    [SubArea("TBGARSystem")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class mstEmployeeController : ControllerBase
    {
        private readonly ImstEmployeeService _ImstEmployeeService;

        public mstEmployeeController(ImstEmployeeService ImstEmployeeService)
        {
            _ImstEmployeeService = ImstEmployeeService;
        }

        [HttpGet("list-chief")]
        public async Task<IActionResult> ListChief()
        {
            Expression<Func<mstEmployee, bool>>? customFilter = null;

            customFilter = _ImstEmployeeService.CombineFiltersHelper(customFilter, f => f.JobTitleName.Contains("Chief") && f.Resign_status == "N");

            var result = await _ImstEmployeeService.GetListAsync(customFilter);
            return Ok(result);
        }
    }
}
