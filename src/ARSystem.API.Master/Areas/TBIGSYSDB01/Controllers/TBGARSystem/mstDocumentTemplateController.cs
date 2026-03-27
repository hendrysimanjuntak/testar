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
    public class mstDocumentTemplateController(ImstDocumentTemplateService ImstDocumentTemplateService) : GeneralController<ImstDocumentTemplateService, mstDocumentTemplate>(ImstDocumentTemplateService)
    {
        [HttpGet("GetByParam")]
        public async Task<IActionResult> GetByParam(string module, string documentName)
        {
            return Ok(await ImstDocumentTemplateService.GetListAsync(filter: f => f.Module == module && f.DocumentName == documentName).ConfigureAwait(false));
        }
    }
}
