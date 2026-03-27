using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Domain.Models.Datatables.FIN.StopAccrue;
using ARSystem.Domain.Models.Datatables.FIN.SubmitOperator;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.SubmitOperator
{
    [Area("ARR")]
    [SubArea("SubmitOperator")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController : ControllerBase
    {
        private readonly IvwSubmitOperatorService _vwSubmitOperatorService;

        public GridController(IvwSubmitOperatorService vwSubmitOperatorService)
        {
            _vwSubmitOperatorService = vwSubmitOperatorService;
        }

        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtSubmitOperator request)
        {
            return Ok(await _vwSubmitOperatorService.GetDataForDataTablesAsync(request, req =>
            {
                Expression<Func<vwSubmitOperator, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.CompanyID))
                {
                    customFilter = _vwSubmitOperatorService.CombineFiltersHelper(
                        customFilter, f => f.CompanyInvoiceID == req.CompanyID)!;
                }

                if (!string.IsNullOrWhiteSpace(req.CustomerID))
                {
                    customFilter = _vwSubmitOperatorService.CombineFiltersHelper(
                        customFilter, f => f.CustomerInvoiceID == req.CustomerID)!;
                }

                if (req.StatusVerificationID.HasValue)
                {
                    customFilter = _vwSubmitOperatorService.CombineFiltersHelper(
                        customFilter, f => f.VerificationStatusID == req.StatusVerificationID)!;
                }

                if (!string.IsNullOrWhiteSpace(req.InvoiceNumber))
                {
                    customFilter = _vwSubmitOperatorService.CombineFiltersHelper(
                        customFilter, f => f.InvoiceNumber == req.InvoiceNumber)!;
                }

                if (!string.IsNullOrWhiteSpace(req.StartDate) &&
                    !string.IsNullOrWhiteSpace(req.EndDate))
                {
                    var start = DateTime.Parse(req.StartDate);
                    var end = DateTime.Parse(req.EndDate);

                    customFilter = _vwSubmitOperatorService.CombineFiltersHelper(
                        customFilter,
                        f => f.ChecklistDateByARData >= start && f.CreatedDate <= end
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.Search?.Value))
                {
                    var keyword = req.Search.Value.Trim();

                    DateTime parsedDate;
                    bool isDateSearch = DateTime.TryParse(keyword, out parsedDate);

                    Expression<Func<vwSubmitOperator, bool>> globalSearch =
                        f =>
                            (f.VerificationStatus ?? "").Contains(keyword) ||
                            (f.InvoiceNumber ?? "").Contains(keyword) ||
                            (isDateSearch &&
                                f.InvoiceDate.HasValue &&
                                f.InvoiceDate.Value.Date == parsedDate.Date) ||
                            (f.InvoiceNonRevenue ?? "").Contains(keyword) ||
                            (f.TaxInvoiceNumber ?? "").Contains(keyword) ||
                            (f.CompanyInvoice ?? "").Contains(keyword) ||
                            (f.CustomerInvoice ?? "").Contains(keyword) ||
                            (isDateSearch &&
                                f.ChecklistDateByARCollection.HasValue &&
                                f.ChecklistDateByARCollection.Value.Date == parsedDate.Date) ||
                            (isDateSearch &&
                                f.ChecklistDateByARData.HasValue &&
                                f.ChecklistDateByARData.Value.Date == parsedDate.Date) ||
                            (f.Remarks ?? "").Contains(keyword);

                    customFilter = _vwSubmitOperatorService.CombineFiltersHelper(
                        customFilter,
                        globalSearch
                    )!;
                }

                return customFilter;
            }));
        }
    }
}
