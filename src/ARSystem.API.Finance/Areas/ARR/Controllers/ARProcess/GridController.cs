using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.ARProcess
{
    [Area("ARR")]
    [SubArea("ARProcess")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController : ControllerBase
    {
        private readonly IvwARProcessService _vwARProcessService;
        public GridController(IvwARProcessService vwARProcessService)
        {
            _vwARProcessService = vwARProcessService;
        }
        public class dtARProcess : DataTablesRequest
        {
            public string? CompanyID { get; set; }
            public string? CustomerID { get; set; }
            public int? StatusReceiptID { get; set; }
            public string? StartDate { get; set; }
            public string? EndDate { get; set; }
            public string? InvoiceNumber { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtARProcess request)
        {
            return Ok(await _vwARProcessService.GetDataForDataTablesAsync(request, req =>
            {
                Expression<Func<vwARProcess, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.CompanyID))
                {
                    customFilter = _vwARProcessService.CombineFiltersHelper(
                        customFilter, f => f.CompanyInvoiceID == req.CompanyID)!;
                }

                if (!string.IsNullOrWhiteSpace(req.CustomerID))
                {
                    customFilter = _vwARProcessService.CombineFiltersHelper(
                        customFilter, f => f.CustomerInvoiceID == req.CustomerID)!;
                }

                if (req.StatusReceiptID.HasValue)
                {
                    customFilter = _vwARProcessService.CombineFiltersHelper(
                        customFilter, f => f.StatusReceiptID == req.StatusReceiptID)!;
                }

                if (!string.IsNullOrWhiteSpace(req.InvoiceNumber))
                {
                    customFilter = _vwARProcessService.CombineFiltersHelper(
                        customFilter, f => f.InvoiceNumber == req.InvoiceNumber)!;
                }

                if (!string.IsNullOrWhiteSpace(req.StartDate) &&
                    !string.IsNullOrWhiteSpace(req.EndDate))
                {
                    var start = DateTime.Parse(req.StartDate);
                    var end = DateTime.Parse(req.EndDate);

                    customFilter = _vwARProcessService.CombineFiltersHelper(
                        customFilter,
                        f => f.CreatedDate >= start && f.CreatedDate <= end
                    )!;
                }

                return customFilter;
            }));
        }
    }
}
