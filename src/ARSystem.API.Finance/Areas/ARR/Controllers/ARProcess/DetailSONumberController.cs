using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using DocumentFormat.OpenXml.Drawing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.ARProcess
{
    [Area("ARR")]
    [SubArea("ARProcess")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DetailSONumberController : ControllerBase
    {
        private readonly IvwARProcessDetailSONumberService _vwARProcessDetailSONumberService;
        public DetailSONumberController(IvwARProcessDetailSONumberService ivwARProcessDetailSONumberService)
        {
            _vwARProcessDetailSONumberService = ivwARProcessDetailSONumberService;
        }

        [HttpGet("GetDetailSONumber")]
        public async Task<IActionResult> GetDetailSONumber(long invoiceID)
        {
            if (invoiceID <= 0)
                return BadRequest("Invalid Invoice ID");

            var result = await _vwARProcessDetailSONumberService
                .GetListAsync(f => f.InvoiceID == invoiceID);

            return Ok(result);
        }

    }
}
