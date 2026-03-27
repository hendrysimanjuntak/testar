using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAUKReview;
using ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.BAUKReview;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.BAUKReview;
using ARSystem.Infrastructure.Data;
using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;


namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.BAUKReview
{
    [Area("NewBAPS")]
    [SubArea("BAUKReview")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController : ControllerBase
    {
        private readonly IvwRANewBAUKReviewService _vwRANewBAUKReviewService;

        public GridController(IvwRANewBAUKReviewService vwRANewBAUKReviewService)
        {
            _vwRANewBAUKReviewService = vwRANewBAUKReviewService;
        }

        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtGridBAUKReview filter)
        {
            return Ok(await _vwRANewBAUKReviewService.GetDataForDataTablesAsync(filter, req =>
            {
                Expression<Func<vwRANewBAUKReview, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.Customer))
                {
                    customFilter = _vwRANewBAUKReviewService.CombineFiltersHelper(
                        customFilter, f => f.Customer == req.Customer)!;
                }

                if (!string.IsNullOrWhiteSpace(req.SONumber))
                {
                    customFilter = _vwRANewBAUKReviewService.CombineFiltersHelper(
                        customFilter, f => f.SONumber == req.SONumber)!;
                }

                if (!string.IsNullOrWhiteSpace(req.SiteIDCompany))
                {
                    customFilter = _vwRANewBAUKReviewService.CombineFiltersHelper(
                        customFilter, f => f.SiteID == req.SiteIDCompany)!;
                }

                if (!string.IsNullOrWhiteSpace(req.CompanyID))
                {
                    customFilter = _vwRANewBAUKReviewService.CombineFiltersHelper(
                        customFilter, f => f.CompanyID == req.CompanyID)!;
                }

                if (req.ProductType.HasValue)
                {
                    customFilter = _vwRANewBAUKReviewService.CombineFiltersHelper(
                        customFilter, f => f.ProductID == req.ProductType)!;
                }

                if (req.Status.HasValue)
                {
                    customFilter = _vwRANewBAUKReviewService.CombineFiltersHelper(
                        customFilter, f => f.ActivityID == req.Status.Value)!;
                }

                return customFilter;
            }));
        }
    }
}
