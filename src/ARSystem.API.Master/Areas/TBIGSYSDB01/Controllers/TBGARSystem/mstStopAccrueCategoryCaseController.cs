using ARSystem.API.Master.Controllers;
using ARSystem.API.Master.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Master.Areas.TBIGSYSDB01.Controllers.TBGARSystem
{
    [ApiController]
    [Area("TBIGSYSDB01")]
    [SubArea("TBGARSystem")]
    public class mstStopAccrueCategoryCaseController(ImstStopAccrueCategoryCaseService CategoryService) : GeneralController<ImstStopAccrueCategoryCaseService, mstStopAccrueCategoryCase>(CategoryService)
    {
        public static class ActionTokens
        {
            public const string CategoryCase = "3412dfa9-9900-4e82-a666-1225a2951748";
        }
    }
}
