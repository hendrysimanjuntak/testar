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
    public class mstCompanyController(ImstCompanyService ImstCompanyService) : GeneralController<ImstCompanyService, mstCompany>(ImstCompanyService)
    {
        [HttpGet("GetCompanyList")]
        public async Task<IActionResult> GetCompanyList()
        {
            var uow = ImstCompanyService.CreateUnitOfWork();
            var query = ImstCompanyService.GetListAsIQueryable(uow);

            query = query.OrderBy(x => x.CompanyName);

            var result = await query
                .Select(x => new
                {
                    x.CompanyAlias,
                    x.CompanyName
                })
                .ToListAsync();

            return Ok(result);
        }

    }
}
