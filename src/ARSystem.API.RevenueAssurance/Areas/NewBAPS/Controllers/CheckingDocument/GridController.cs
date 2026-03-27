using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.CheckingDocument;
using ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.CheckingDocument;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS;
using ARSystem.Infrastructure.Data;
using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;


namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.CheckingDocument
{
    [Area("NewBAPS")]
    [SubArea("CheckingDocument")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController : ControllerBase
    {
        private readonly IvwRANewCheckingDocumentService _vwRANewCheckingDocumentService;

        public GridController(IvwRANewCheckingDocumentService vwRANewCheckingDocumentService)
        {
            _vwRANewCheckingDocumentService = vwRANewCheckingDocumentService;
        }

        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtGridFilterRequest filter)
        {
            return Ok(await _vwRANewCheckingDocumentService.GetDataForDataTablesAsync(filter, req =>
            {
                Expression<Func<vwRANewCheckingDocument, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.Customer))
                {
                    customFilter = _vwRANewCheckingDocumentService.CombineFiltersHelper(
                        customFilter, f => f.Customer == req.Customer)!;
                }

                if (!string.IsNullOrWhiteSpace(req.SONumber))
                {
                    customFilter = _vwRANewCheckingDocumentService.CombineFiltersHelper(
                        customFilter, f => f.SONumber == req.SONumber)!;
                }

                if (!string.IsNullOrWhiteSpace(req.SiteIDCompany))
                {
                    customFilter = _vwRANewCheckingDocumentService.CombineFiltersHelper(
                        customFilter, f => f.SiteID == req.SiteIDCompany)!;
                }

                if (!string.IsNullOrWhiteSpace(req.CompanyID))
                {
                    customFilter = _vwRANewCheckingDocumentService.CombineFiltersHelper(
                        customFilter, f => f.CompanyID == req.CompanyID)!;
                }

                if (!string.IsNullOrWhiteSpace(req.ProductType))
                {
                    customFilter = _vwRANewCheckingDocumentService.CombineFiltersHelper(
                        customFilter, f => f.Product == req.ProductType)!;
                }

                if (req.Status.HasValue)
                {
                    customFilter = _vwRANewCheckingDocumentService.CombineFiltersHelper(
                        customFilter, f => f.ActivityID == req.Status.Value)!;
                }

                return customFilter;
            }));
        }
    }
}
