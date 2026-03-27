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
    public class vwSignatureUserController(IvwSignatureUserService ISignatureUserService) : GeneralController<IvwSignatureUserService, vwSignatureUser>(ISignatureUserService)
    {
        [HttpGet("GetSignatureUser")]
        public async Task<IActionResult> GetSignatureUser()
        {
            var uow = ISignatureUserService.CreateUnitOfWork();
            var query = ISignatureUserService.GetListAsIQueryable(uow);

            query = query.OrderBy(x => x.Name);

            var result = await query
                .Select(x => new
                {
                    x.UserID,
                    x.Name,
                    x.PositionCode
                })
                .ToListAsync();

            return Ok(result);
        }
    }
}
