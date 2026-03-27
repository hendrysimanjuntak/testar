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
    public class mstStopAccrueStatusController(ImstStopAccrueStatusService ImstFINStopAccrueStatusService) : GeneralController<ImstStopAccrueStatusService, mstStopAccrueStatus>(ImstFINStopAccrueStatusService)
    {
        public static class ActionTokens
        {
            public const string Status = "09c76ab7-9c8a-4866-95de-51ba30759839";
        }
    }
}
