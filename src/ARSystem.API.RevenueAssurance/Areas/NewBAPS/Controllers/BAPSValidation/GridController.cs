using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.BAPSValidation;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using System.Reflection;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.BAPSValidation
{
    [Area("NewBAPS")]
    [SubArea("BapsValidation")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController : ControllerBase
    {
        private readonly IvwRABAPSValidationService _vwRABAPSValidationService;
        private readonly IvwRABAPSValidationListSONumberService _vwRABAPSValidationListSONumberService;
        public GridController(IvwRABAPSValidationService vwRABAPSValidationReadyService, IvwRABAPSValidationListSONumberService vwRABAPSValidationListSONumberService)
        {
            _vwRABAPSValidationService = vwRABAPSValidationReadyService;
            _vwRABAPSValidationListSONumberService = vwRABAPSValidationListSONumberService;
        }

        [HttpPost]
        public async Task<IActionResult> GetGridReady([FromBody] dtGridBAPSValidation filter)
        {
            return Ok(await _vwRABAPSValidationService.GetDataForDataTablesAsync(filter, req =>
            {
                Expression<Func<vwRABAPSValidation, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.Customer))
                {
                    customFilter = _vwRABAPSValidationService.CombineFiltersHelper(
                        customFilter, f => f.Customer == req.Customer)!;
                }

                if (!string.IsNullOrWhiteSpace(req.SONumber))
                {
                    customFilter = _vwRABAPSValidationService.CombineFiltersHelper(
                        customFilter, f => f.SONumber == req.SONumber)!;
                }

                if (!string.IsNullOrWhiteSpace(req.SiteIDCompany))
                {
                    customFilter = _vwRABAPSValidationService.CombineFiltersHelper(
                        customFilter, f => f.SiteID == req.SiteIDCompany)!;
                }

                if (!string.IsNullOrWhiteSpace(req.CompanyAlias))
                {
                    customFilter = _vwRABAPSValidationService.CombineFiltersHelper(
                        customFilter, f => f.CompanyAlias == req.CompanyAlias)!;
                }

                if (req.ProductType.HasValue)
                {
                    customFilter = _vwRABAPSValidationService.CombineFiltersHelper(
                        customFilter, f => f.ProductID == req.ProductType)!;
                }

                if (req.BAPSTypeID.HasValue)
                {
                    customFilter = _vwRABAPSValidationService.CombineFiltersHelper(
                        customFilter, f => f.BAPSTypeID == req.BAPSTypeID)!;
                }

                //if (req.StartDate.HasValue && req.EndDate.HasValue)
                //{
                //    customFilter = _vwRABAPSValidationService.CombineFiltersHelper(
                //        customFilter,
                //        f => f.CreatedBAPSDate >= req.StartDate && f.CreatedBAPSDate <= req.EndDate
                //    )!;
                //}

                if (req.StartDate.HasValue && req.EndDate.HasValue)
                {
                    var startDate = DateOnly.FromDateTime(req.StartDate.Value);
                    var endDate = DateOnly.FromDateTime(req.EndDate.Value);

                    customFilter = _vwRABAPSValidationService.CombineFiltersHelper(
                        customFilter,
                        f => f.CreatedBAPSDate >= startDate
                          && f.CreatedBAPSDate <= endDate
                    )!;
                }

                if (req.Status.HasValue)
                {
                    customFilter = _vwRABAPSValidationService.CombineFiltersHelper(
                        customFilter, f => f.Status == req.Status)!;
                }

                return customFilter;
            }));
        }

        [HttpPost("GetGridListSONumber")]
        public async Task<IActionResult> GetGridListSONumber([FromBody] dtGridBAPSValidationListSONumber filter)
        {
            return Ok(await _vwRABAPSValidationListSONumberService.GetDataForDataTablesAsync(filter, req =>
            {
                Expression<Func<vwRABAPSValidationListSONumber, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.Company))
                {
                    customFilter = _vwRABAPSValidationListSONumberService.CombineFiltersHelper(
                        customFilter, f => f.CompanyID == req.Company)!;
                }

                if (!string.IsNullOrWhiteSpace(req.Customer))
                {
                    customFilter = _vwRABAPSValidationListSONumberService.CombineFiltersHelper(
                        customFilter, f => f.CustomerID == req.Customer)!;
                }


                if (req.Product.HasValue)
                {
                    customFilter = _vwRABAPSValidationListSONumberService.CombineFiltersHelper(
                        customFilter, f => f.ProductID == req.Product)!;
                }

                if (req.SIRO.HasValue)
                {
                    customFilter = _vwRABAPSValidationListSONumberService.CombineFiltersHelper(
                        customFilter, f => f.SIRO == req.SIRO)!;
                }

                if (req.BAPSType.HasValue)
                {
                    customFilter = _vwRABAPSValidationListSONumberService.CombineFiltersHelper(
                        customFilter, f => f.BAPSTypeID == req.BAPSType)!;
                }

                if (!string.IsNullOrWhiteSpace(req.BAUKDateYear))
                {
                    customFilter = _vwRABAPSValidationListSONumberService.CombineFiltersHelper(
                        customFilter, f => f.BAUKDateYear == req.BAUKDateYear)!;
                }

                if (req.SIRO == 0)
                {
                    customFilter = _vwRABAPSValidationListSONumberService.CombineFiltersHelper(
                       customFilter, f => f.mstARActivityStatusID == 2)!;
                }

                if (!string.IsNullOrWhiteSpace(req.Search?.Value))
                {
                    var keyword = req.Search.Value.Trim();
                }
                return customFilter;
            }));
        }
    }
}
