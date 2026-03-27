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
    public class idxCompanyGroupController(IidxCompanyGroupService IidxCompanyGroupService) : GeneralController<IidxCompanyGroupService, idxCompanyGroup>(IidxCompanyGroupService)
    {
        public static class ActionTokens
        {
            //public const string Get = "35add090-688e-4f6b-a0ec-27690b9db560";
            public const string Get = "11111111-1111-1111-1111-111111111111";
            public const string GetById = "22222222-2222-2222-2222-222222222222";
            public const string Post = "33333333-3333-3333-3333-333333333333";
            public const string Put = "44444444-4444-4444-4444-444444444444";
            public const string PostBulk = "55555555-5555-5555-5555-555555555555";
            public const string PutBulk = "66666666-6666-6666-6666-666666666666";
            public const string Upsert = "77777777-7777-7777-7777-777777777777";
            public const string synchronize = "88888888-8888-8888-8888-888888888888";
        }
    }
}
