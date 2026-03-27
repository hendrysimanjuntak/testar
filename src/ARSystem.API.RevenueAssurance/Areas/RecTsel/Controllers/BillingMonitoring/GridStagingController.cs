using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Domain.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.BillingMonitoring;
using Microsoft.Extensions.Options;

namespace ARSystem.API.RevenueAssurance.Areas.RecTsel.Controllers.BillingMonitoring
{
    [Area("RecTsel")]
    [SubArea("BillingMonitoring")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class GridStagingController(IstgBAPSAssetSitesService IstgBAPSAssetSitesService) : ControllerBase
    {

        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtBillingMonitoring filter)
        {

            return Ok(await IstgBAPSAssetSitesService.GetDataForDataTablesAsync(filter, fil =>
            {
                Expression<Func<stgBAPSAssetSites, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(fil.CompanyID))
                {
                    customFilter = IstgBAPSAssetSitesService.CombineFiltersHelper(
                        customFilter,
                        f => f.CompanyInvoiceID == fil.CompanyID
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(fil.CustomerID))
                {
                    customFilter = IstgBAPSAssetSitesService.CombineFiltersHelper(
                        customFilter,
                        f => f.CustomerID == fil.CustomerID
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(fil.ProductTypeID.ToString()))
                {
                    customFilter = IstgBAPSAssetSitesService.CombineFiltersHelper(
                        customFilter,
                        f => f.ProductTypeID == fil.ProductTypeID
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(fil.RegionID.ToString()))
                {
                    customFilter = IstgBAPSAssetSitesService.CombineFiltersHelper(
                        customFilter,
                        f => f.RegionID == fil.RegionID
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(fil.SONumber))
                {
                    customFilter = IstgBAPSAssetSitesService.CombineFiltersHelper(
                        customFilter,
                        f => f.SONumber == fil.SONumber
                    )!;
                }
                return customFilter;
            }));
        }
    }
}
