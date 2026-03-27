using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Domain.Models.Datatables.FIN.ChecklistInvoice;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.ChecklistInvoice
{
    [Area("ARD")]
    [SubArea("ChecklistInvoice")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController : ControllerBase
    {
        private readonly IvwChecklistInvoiceService _vwChecklistInvoiceService;

        public GridController(IvwChecklistInvoiceService vwChecklistInvoiceService)
        {
            _vwChecklistInvoiceService = vwChecklistInvoiceService;
        }

        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtChecklistInvoice request)
        {
            return Ok(await _vwChecklistInvoiceService.GetDataForDataTablesAsync(request, req =>
            {
                Expression<Func<vwChecklistInvoice, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.CompanyId))
                {
                    customFilter = _vwChecklistInvoiceService.CombineFiltersHelper(
                        customFilter, f => f.CompanyInvoiceID == req.CompanyId)!;
                }

                if (!string.IsNullOrWhiteSpace(req.CustomerId))
                {
                    customFilter = _vwChecklistInvoiceService.CombineFiltersHelper(
                        customFilter, f => f.CustomerInvoiceID == req.CustomerId)!;
                }

                if (req.StatusVerificationID.HasValue)
                {
                    customFilter = _vwChecklistInvoiceService.CombineFiltersHelper(
                        customFilter, f => f.mstARActivityStatusID == req.StatusVerificationID)!;
                }

                if (req.InvoiceTermTypeID.HasValue)
                {
                    customFilter = _vwChecklistInvoiceService.CombineFiltersHelper(
                        customFilter, f => f.mstInvoiceTermTypeID == req.InvoiceTermTypeID)!;
                }

                if (!string.IsNullOrWhiteSpace(req.InvoiceNumber))
                {
                    customFilter = _vwChecklistInvoiceService.CombineFiltersHelper(
                        customFilter, f => f.InvoiceNumber == req.InvoiceNumber)!;
                }

                if (!string.IsNullOrWhiteSpace(req.StartDate) &&
                    !string.IsNullOrWhiteSpace(req.EndDate))
                {
                    var start = DateTime.Parse(req.StartDate);
                    var end = DateTime.Parse(req.EndDate);

                    customFilter = _vwChecklistInvoiceService.CombineFiltersHelper(
                        customFilter,
                        f => f.PostingDate >= start && f.PostingDate <= end
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.Search?.Value))
                {
                    var keyword = req.Search.Value.Trim();

                    DateTime parsedDate;
                    bool isDateSearch = DateTime.TryParse(keyword, out parsedDate);

                    Expression<Func<vwChecklistInvoice, bool>> globalSearch =
                        f =>
                            (f.VerificationStatus ?? "").Contains(keyword) ||
                            (f.InvoiceNumber ?? "").Contains(keyword) ||
                            (isDateSearch &&
                                f.InvoiceDate.HasValue &&
                                f.InvoiceDate.Value.Date == parsedDate.Date) ||
                            (f.InvoiceTemp ?? "").Contains(keyword) ||
                            (f.InvoiceTermType ?? "").Contains(keyword) ||
                            (f.TaxNumber ?? "").Contains(keyword) ||
                            (f.CompanyInvoice ?? "").Contains(keyword) ||
                            (f.CustomerInvoice ?? "").Contains(keyword) ||
                            (f.PostedBy ?? "").Contains(keyword) ||
                            (f.Remarks ?? "").Contains(keyword) ||
                            (f.InvoiceNonRevenue ?? "").Contains(keyword);

                    customFilter = _vwChecklistInvoiceService.CombineFiltersHelper(
                        customFilter,
                        globalSearch
                    )!;
                }


                return customFilter;
            }));
        }
    }
}
