using ARSystem.API.Master.Controllers;
using ARSystem.API.Master.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ARSystem.API.Master.Areas.TBIGSYSDB01.Controllers.TBiGSys
{
    [ApiController]
    [Area("TBIGSYSDB01")]
    [SubArea("TBiGSys")]
    public class mstCustomerController(ImstCustomerService ImstCustomerService) : GeneralController<ImstCustomerService, mstCustomer>(ImstCustomerService)
    {
        [HttpGet("GetSimple")]
        public async Task<IActionResult> GetSimple(bool? isTelco = null)
        {
            var uow = ImstCustomerService.CreateUnitOfWork();
            var query = ImstCustomerService.GetListAsIQueryable(uow);

            // FILTER by IsTelco (optional)
            if (isTelco.HasValue)
            {
                query = query.Where(x => x.IsTelco == isTelco.Value);
            }

            // FIXED ORDER BY
            query = query.OrderBy(x => x.CustomerName);

            var result = await query
                .Select(x => new
                {
                    x.CustomerID,
                    x.CustomerName
                })
                .ToListAsync();

            return Ok(result);
        }
    }
}
