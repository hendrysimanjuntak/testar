using ARSystem.API.TaxAcct.Middleware;
using ARSystem.Application.Interfaces.Modules.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.TaxAcct.Areas.RAS.Controllers.StopAccrue
{
    [Area("RAS")]
    [SubArea("StopAccrue")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class SONumberUploadedController : ControllerBase
    {
        private readonly IStopAccrueSONumberUploadedValidateService _IStopAccrueSONumberUploadedValidateService;

        public SONumberUploadedController(IStopAccrueSONumberUploadedValidateService IStopAccrueSONumberUploadedValidateService)
        {
            _IStopAccrueSONumberUploadedValidateService = IStopAccrueSONumberUploadedValidateService;
        }
        public static class ActionTokens
        {
            public const string SONumberUploaded = "03a751e1-4ae1-4502-94cb-d41d15420ab1";
        }

        [HttpGet("{trxStopAccrueID}")]
        public async Task<IActionResult> GetByTrxStopAccrueID(int trxStopAccrueID)
        {
            var result = await _IStopAccrueSONumberUploadedValidateService.ValidateSONumber(trxStopAccrueID);
            return Ok(result);
        }
    }
}
