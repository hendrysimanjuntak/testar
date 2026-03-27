using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.AdjustAmountApproval
{
    [Area("NewBAPS")]
    [SubArea("AdjustAmountApproval")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class SONumberListController : ControllerBase
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IvwRABAPSAdjustAmountSONumberListService _vwRABAPSAdjustAmountSONumberListService;
        private readonly CurrentUser _user;
        public SONumberListController(
            IvwRABAPSAdjustAmountSONumberListService vwRABAPSAdjustAmountSONumberListService, 
            IUnitOfWorkFactory unitOfWorkFactory,
            IApplicationContext applicationContext)
        {
            _vwRABAPSAdjustAmountSONumberListService = vwRABAPSAdjustAmountSONumberListService;
            _unitOfWorkFactory = unitOfWorkFactory;
            _user = applicationContext.User;
        }

        [HttpGet("GetDdlSONumber")]
        public async Task<IActionResult> GetDdlSONum()
        {
            var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

            var result = await _vwRABAPSAdjustAmountSONumberListService
                .GetListAsIQueryable(uowAR)
                .Where(x => x.ActivityOwner.Contains(_user.UserId))
                .Select(x => x.SONumber)
                .ToListAsync();

            return Ok(result);
        }
    }
}
