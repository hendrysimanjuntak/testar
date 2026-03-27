using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.AdjustAmountApproval;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.AdjustAmountApproval
{
    [Area("NewBAPS")]
    [SubArea("AdjustAmountApproval")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController : ControllerBase
    {
        private readonly IvwAdjustAmountApprovalService _vwAdjustAmountApprovalService;
        private readonly CurrentUser _user;

        public GridController(
            IvwAdjustAmountApprovalService vwAdjustAmountApprovalService,
            IApplicationContext applicationContext)
        {
            _vwAdjustAmountApprovalService = vwAdjustAmountApprovalService;
            _user = applicationContext.User;
        }

        [HttpPost]
        public async Task<IActionResult> GetGrid(dtGridAdjustAmountApproval filter)
        {
            return Ok(await _vwAdjustAmountApprovalService.GetDataForDataTablesAsync(filter, req =>
            {
                Expression<Func<vwAdjustAmountApproval, bool>> customFilter = f => true;
                if (filter.SONumber != null && filter.SONumber.Any())
                {
                    customFilter = _vwAdjustAmountApprovalService.CombineFiltersHelper(
                        customFilter, f => filter.SONumber.Contains(f.SONumber))!;
                }
                customFilter = _vwAdjustAmountApprovalService.CombineFiltersHelper(
                    customFilter,
                    f => f.ActivityOwner == _user.UserId
                )!;
                return customFilter;
            }));
        }
    }
}
