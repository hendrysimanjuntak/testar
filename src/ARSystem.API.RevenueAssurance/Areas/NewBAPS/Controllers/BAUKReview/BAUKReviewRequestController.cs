using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Entities;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAUKReview;
using ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.BAUKReview;
using ARSystem.Domain.Models.ViewModels.BADownTime;
using ARSystem.Domain.Models.ViewModels.BAUKReview;
using Microsoft.AspNetCore.Mvc;
using SecureAccessServiceReference;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.BAUKReview
{
    [Area("NewBAPS")]
    [SubArea("BAUKReview")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class BAUKReviewRequestController(IBAUKReviewRequestService _service) : ControllerBase
    {
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] vmNewBapsBAUKReview dataPost)
        {
            var result = await _service.Create(dataPost);
            return Ok(result);
        }
    }
}
