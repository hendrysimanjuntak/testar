using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.BAPSValidation;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.NewBAPS.BAPSValidationBulky;
using DocumentFormat.OpenXml.Drawing;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.BAPSValidationBulky
{
    [Area("NewBAPS")]
    [SubArea("BAPSValidationBulky")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController : ControllerBase
    {
        private readonly IvwRABAPSValidationBulkyService _vwRABAPSValidationBulky;
        private readonly IvwRABAPSValidationBulkyListSONumberService _vwRABAPSValidationBulkyListSONumber;

        public GridController(IvwRABAPSValidationBulkyService vwRABAPSValidationBulky, IvwRABAPSValidationBulkyListSONumberService vwRABAPSValidationBulkyListSONumber)
        {
            _vwRABAPSValidationBulky = vwRABAPSValidationBulky;
            _vwRABAPSValidationBulkyListSONumber = vwRABAPSValidationBulkyListSONumber;
        }

        [HttpPost]
        public async Task<IActionResult> Grid([FromBody] dtGridBAPSValidation filter)
        {
            return Ok(await _vwRABAPSValidationBulky.GetDataForDataTablesAsync(filter, req =>
            {
                Expression<Func<vwRABAPSValidationBulky, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.Customer))
                {
                    customFilter = _vwRABAPSValidationBulky.CombineFiltersHelper(
                        customFilter, f => f.Customer == req.Customer)!;
                }

                if (!string.IsNullOrWhiteSpace(req.SONumber))
                {
                    customFilter = _vwRABAPSValidationBulky.CombineFiltersHelper(
                        customFilter, f => f.SONumber == req.SONumber)!;
                }

                if (!string.IsNullOrWhiteSpace(req.SiteIDCompany))
                {
                    customFilter = _vwRABAPSValidationBulky.CombineFiltersHelper(
                        customFilter, f => f.SiteID == req.SiteIDCompany)!;
                }

                if (!string.IsNullOrWhiteSpace(req.CompanyAlias))
                {
                    customFilter = _vwRABAPSValidationBulky.CombineFiltersHelper(
                        customFilter, f => f.CompanyAlias == req.CompanyAlias)!;
                }

                if (req.ProductType.HasValue)
                {
                    customFilter = _vwRABAPSValidationBulky.CombineFiltersHelper(
                        customFilter, f => f.ProductID == req.ProductType)!;
                }

                if (req.BAPSTypeID.HasValue)
                {
                    customFilter = _vwRABAPSValidationBulky.CombineFiltersHelper(
                        customFilter, f => f.BAPSTypeID == req.BAPSTypeID)!;
                }

                if (req.Status.HasValue)
                {
                    customFilter = _vwRABAPSValidationBulky.CombineFiltersHelper(
                        customFilter, f => f.Status == req.Status)!;
                }

                return customFilter;
            }));
        }

        [HttpPost("GetGridListSONumber")]
        public async Task<IActionResult> GetGridListSONumber([FromBody] dtGridBAPSValidationBulkyListSONumber filter)
        {
            return Ok(await _vwRABAPSValidationBulkyListSONumber.GetDataForDataTablesAsync(filter, req =>
            {
                Expression<Func<vwRABAPSValidationBulkyListSONumber, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.Company))
                {
                    customFilter = _vwRABAPSValidationBulkyListSONumber.CombineFiltersHelper(
                        customFilter, f => f.CompanyID == req.Company)!;
                }

                if (!string.IsNullOrWhiteSpace(req.Customer))
                {
                    customFilter = _vwRABAPSValidationBulkyListSONumber.CombineFiltersHelper(
                        customFilter, f => f.CustomerID == req.Customer)!;
                }


                if (req.Product.HasValue)
                {
                    customFilter = _vwRABAPSValidationBulkyListSONumber.CombineFiltersHelper(
                        customFilter, f => f.ProductID == req.Product)!;
                }

                if (req.SIRO.HasValue)
                {
                    customFilter = _vwRABAPSValidationBulkyListSONumber.CombineFiltersHelper(
                        customFilter, f => f.SIRO == req.SIRO)!;
                }

                if (req.BAPSType.HasValue)
                {
                    customFilter = _vwRABAPSValidationBulkyListSONumber.CombineFiltersHelper(
                        customFilter, f => f.BAPSTypeID == req.BAPSType)!;
                }

                if (!string.IsNullOrWhiteSpace(req.BAUKDateYear))
                {
                    customFilter = _vwRABAPSValidationBulkyListSONumber.CombineFiltersHelper(
                        customFilter, f => f.BAUKDateYear == req.BAUKDateYear)!;
                }

                if (!string.IsNullOrWhiteSpace(req.Search?.Value))
                {
                    var keyword = req.Search.Value.Trim();
                }
                return customFilter;
            }));
        }

        [HttpPost("GetListAllSONumbers")]
        public async Task<IActionResult> GetListAllSONumbers([FromBody] dtGridBAPSValidationBulkyListSONumber filter)
        {
            var allSelectedData = await _vwRABAPSValidationBulkyListSONumber.GetDataByFilterAsync(filter, req =>
            {
                Expression<Func<vwRABAPSValidationBulkyListSONumber, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.Company))
                {
                    customFilter = _vwRABAPSValidationBulkyListSONumber.CombineFiltersHelper(
                        customFilter, f => f.CompanyID == req.Company)!;
                }

                if (!string.IsNullOrWhiteSpace(req.Customer))
                {
                    customFilter = _vwRABAPSValidationBulkyListSONumber.CombineFiltersHelper(
                        customFilter, f => f.CustomerID == req.Customer)!;
                }

                if (req.Product.HasValue)
                {
                    customFilter = _vwRABAPSValidationBulkyListSONumber.CombineFiltersHelper(
                        customFilter, f => f.ProductID == req.Product)!;
                }

                if (req.SIRO.HasValue)
                {
                    customFilter = _vwRABAPSValidationBulkyListSONumber.CombineFiltersHelper(
                        customFilter, f => f.SIRO == req.SIRO)!;
                }

                if (req.BAPSType.HasValue)
                {
                    customFilter = _vwRABAPSValidationBulkyListSONumber.CombineFiltersHelper(
                        customFilter, f => f.BAPSTypeID == req.BAPSType)!;
                }

                if (!string.IsNullOrWhiteSpace(req.BAUKDateYear))
                {
                    customFilter = _vwRABAPSValidationBulkyListSONumber.CombineFiltersHelper(
                        customFilter, f => f.BAUKDateYear == req.BAUKDateYear)!;
                }

                if (!string.IsNullOrWhiteSpace(req.Search?.Value))
                {
                    var keyword = req.Search.Value.Trim().ToLower();

                    customFilter = _vwRABAPSValidationBulkyListSONumber.CombineFiltersHelper(
                        customFilter,
                        f => f.SONumber.ToLower().Contains(keyword) ||
                             f.SiteName.ToLower().Contains(keyword) ||
                             f.CustomerID.ToLower().Contains(keyword) ||      
                             f.SiteID.ToLower().Contains(keyword) ||
                             f.SiteIDCustomer.ToLower().Contains(keyword) ||
                             f.SiteNameCustomer.ToLower().Contains(keyword) ||
                             f.CompanyName.ToLower().Contains(keyword) ||   
                             f.SIRO.ToString().Contains(keyword) ||
                             f.STIPNumber.ToLower().Contains(keyword) ||
                             f.STIPCategory.ToLower().Contains(keyword) ||
                             f.ProductID.ToString().Contains(keyword) ||
                             f.MLANumber.ToLower().Contains(keyword) ||
                             f.PONumber.ToLower().Contains(keyword)
                    )!;
                }

                return customFilter;
            });


            var result = allSelectedData.Select(f => new
            {
                soNumber = f.SONumber,         
                siro = f.SIRO,                  
                bapsTypeID = f.BAPSTypeID,      
                productID = f.ProductID,        
                siteID = f.SiteID,              
                siteIDCustomer = f.SiteIDCustomer,
                stipid = f.STIPID,              
                customerID = f.CustomerID,      
                siteName = f.SiteName,        
                siteNameCustomer = f.SiteNameCustomer, 
                companyID = f.CompanyID,      
                companyName = f.CompanyName,  
                stipNumber = f.STIPNumber,     
                stipCategory = f.STIPCategory, 
                product = f.ProductID,        
                mlaDate = f.MLADate,           
                mlaNumber = f.MLANumber,        
                baukDate = f.BAUKDate,       
                poNumber = f.PONumber,     
                poInputDate = f.POInputDate,   
                poDate = f.PODate,            
            }).ToList();

            return Ok(new { data = result });
        }
    }
}
