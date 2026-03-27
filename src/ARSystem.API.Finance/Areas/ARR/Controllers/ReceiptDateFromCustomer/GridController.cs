using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables;
using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Linq.Expressions;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.ReceiptDateFromCustomer
{
    [Area("ARR")]
    [SubArea("ReceiptDateFromCustomer")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController : ControllerBase
    {
        private readonly IvwReceiptDateFromCustomerService _vwReceiptDateFromCustomerService;
        public GridController(IvwReceiptDateFromCustomerService ivwReceiptDateFromCustomerService)
        {
            _vwReceiptDateFromCustomerService = ivwReceiptDateFromCustomerService;
        }
        public class dtReceiptDateFromCustomer : DataTablesRequest
        {
            public string? InvoiceNumber { get; set; }
            public string? StartDate { get; set; }
            public string? EndDate { get; set; }
        }
        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtReceiptDateFromCustomer request)
        {
            if (request == null)
                return BadRequest("Request body is null");

            return Ok(await _vwReceiptDateFromCustomerService.GetDataForDataTablesAsync(
                request,
                req =>
                {
                    Expression<Func<vwReceiptDateFromCustomer, bool>> customFilter = f => true;
                    if (!string.IsNullOrWhiteSpace(req.InvoiceNumber))
                    {
                        customFilter = _vwReceiptDateFromCustomerService.CombineFiltersHelper(
                            customFilter,
                            f => f.InvoiceNumber == req.InvoiceNumber
                        )!;
                    }

                    if (!string.IsNullOrWhiteSpace(req.StartDate) &&
                        !string.IsNullOrWhiteSpace(req.EndDate) &&
                        DateOnly.TryParseExact(
                            req.StartDate,
                            "dd-MMM-yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out var start
                        ) &&
                        DateOnly.TryParseExact(
                            req.EndDate,
                            "dd-MMM-yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out var end
                        ))
                    {
                        customFilter = _vwReceiptDateFromCustomerService.CombineFiltersHelper(
                            customFilter,
                            f =>
                                f.UploadedDate.HasValue &&
                                f.UploadedDate.Value >= start &&
                                f.UploadedDate.Value <= end
                        )!;
                    }

                    return customFilter;
                }
            ));
        }
    }
}
