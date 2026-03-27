using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Domain.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.BillingMonitoring;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.API.Recurring.Controllers;


namespace ARSystem.API.RevenueAssurance.Areas.RecTsel.Controllers.BillingMonitoring
{
    [Area("RecTsel")]
    [SubArea("BillingMonitoring")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class DetailTenantInfoController(IvwRABillingMonitoringTenantInfoService _IvwRABillingMonitoringTenantInfoService) : ControllerBase
    {
        [HttpGet("{trxID}")]
        public async Task<IActionResult> Detail(int trxID)
        {
            var result = await _IvwRABillingMonitoringTenantInfoService.GetListAsync(filter: f => f.ID == trxID);
            return Ok(result);
        }
    }
}
