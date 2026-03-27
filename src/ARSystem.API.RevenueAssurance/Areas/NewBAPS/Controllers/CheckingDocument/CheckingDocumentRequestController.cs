using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Entities;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.CheckingDocument;
using ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.CheckingDocument;
using ARSystem.Domain.Models.ViewModels.BADownTime;
using ARSystem.Domain.Models.ViewModels.CheckingDocument;
using Microsoft.AspNetCore.Mvc;
using SecureAccessServiceReference;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.CheckingDocument
{
    [Area("NewBAPS")]
    [SubArea("CheckingDocument")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class CheckingDocumentRequestController(ICheckingDocumentRequestService _service) : ControllerBase
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] vmNewBapsCheckingDocument dataPost)
        {
            var result = await _service.Create(dataPost);
            return Ok(result).WithMessage(HttpContext, $"Data has been saved successfully.");
        }
    }
}
