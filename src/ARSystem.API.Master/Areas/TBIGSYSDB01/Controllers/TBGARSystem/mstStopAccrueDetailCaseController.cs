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
    public class mstStopAccrueDetailCaseController(ImstStopAccrueDetailCaseService DetailCaseService) : GeneralController<ImstStopAccrueDetailCaseService, mstStopAccrueDetailCase>(DetailCaseService)
    {
        public static class ActionTokens
        {
            public const string DetailCase = "55ea8364-fe7e-4723-a268-174dee65a9ed";
        }
    }
}
