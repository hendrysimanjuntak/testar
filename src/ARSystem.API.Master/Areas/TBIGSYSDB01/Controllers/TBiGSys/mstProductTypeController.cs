using ARSystem.API.Master.Controllers;
using ARSystem.API.Master.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Master.Areas.TBIGSYSDB01.Controllers.TBiGSys
{
    [ApiController]
    [Area("TBIGSYSDB01")]
    [SubArea("TBiGSys")]
    public class mstProductTypeController(ImstProductTypeService ImstProductTypeService) : GeneralController<ImstProductTypeService, mstProductType>(ImstProductTypeService)
    {
    }
}
