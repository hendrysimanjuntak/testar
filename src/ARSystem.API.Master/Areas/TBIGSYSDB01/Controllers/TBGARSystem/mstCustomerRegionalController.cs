using ARSystem.API.Master.Controllers;
using ARSystem.API.Master.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ARSystem.API.Master.Areas.TBIGSYSDB01.Controllers.TBGARSystem
{
    [ApiController]
    [Area("TBIGSYSDB01")]
    [SubArea("TBGARSystem")]
    public class mstCustomerRegionalController(ImstCustomerRegionalService ImstCustomerRegionalService) : GeneralController<ImstCustomerRegionalService, mstCustomerRegional>(ImstCustomerRegionalService)
    {
        [HttpGet("GetCustomerRegional")]
        public async Task<IActionResult> GetCustomerRegional(string? customerInvoice)
        {
            var uow = ImstCustomerRegionalService.CreateUnitOfWork();
            var query = ImstCustomerRegionalService.GetListAsIQueryable(uow);

            if (!string.IsNullOrWhiteSpace(customerInvoice))
            {
                query = query.Where(x => x.CustomerID == customerInvoice);
            }

            query = query.OrderBy(x => x.CustomerID);

            var result = await query
                .Select(x => new
                {
                    x.CustomerRegion
                })
                .ToListAsync();

            return Ok(result);
        }
    }
}
