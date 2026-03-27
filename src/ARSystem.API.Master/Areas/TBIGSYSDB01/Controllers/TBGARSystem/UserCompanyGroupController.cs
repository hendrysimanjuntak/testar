using ARSystem.API.Master.Middleware;
using ARSystem.Application.Interfaces.Modules.Master;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Master.Areas.TBIGSYSDB01.Controllers.TBGARSystem
{
    [ApiController]
    [Area("TBIGSYSDB01")]
    [SubArea("TBGARSystem")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class UserCompanyGroupController(IUserCompanyGroupService _userCompanyGroupService) : ControllerBase
    {
        [HttpGet("{UserID}")]
        public async Task<IActionResult> GetUserCompany(string UserID)
        {
            var result = await _userCompanyGroupService.GetUserCompanyGroup(UserID);
            return Ok(result);
        }
    }
}
