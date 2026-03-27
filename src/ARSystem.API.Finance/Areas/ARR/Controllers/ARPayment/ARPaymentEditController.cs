using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ARPayment;
using ARSystem.Domain.Models.ViewModels.FIN.ARPayment;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.ARPayment
{
    [Area("ARR")]
    [SubArea("ARPayment")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class ARPaymentEditController : ControllerBase
    {
        private readonly IARPaymentValidateEditService _service;

        public ARPaymentEditController(IARPaymentValidateEditService service)
        {
            _service = service;
        }

        [HttpPost("ValidateEdit")]
        public async Task<IActionResult> ValidateEdit([FromBody] vmARPaymentEdit post)
        {
            var result = await _service.ValidateEdit(post);

            return Ok(result);
        }

    }
}
