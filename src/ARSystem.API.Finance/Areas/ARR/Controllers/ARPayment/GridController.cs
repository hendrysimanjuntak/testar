using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Linq.Expressions;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.ARPayment
{
    [Area("ARR")]
    [SubArea("ARPayment")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController : ControllerBase
    {
        private readonly IvwARPaymentSingleService _vwARPaymentSingleService;
        private readonly IvwARPaymentService _ivwARPaymentService;

        public GridController(IvwARPaymentSingleService vwARPaymentSingleService, IvwARPaymentService ivwARPaymentService)
        {
            _vwARPaymentSingleService = vwARPaymentSingleService;
            _ivwARPaymentService = ivwARPaymentService;
        }

        [HttpPost("")]
        public async Task<IActionResult> GetGrid([FromBody] dtARPayment request)
        {
            return Ok(await _ivwARPaymentService.GetDataForDataTablesAsync(request, req =>
            {
                Expression<Func<vwARPayment, bool>> customFilter = f => true;
                if (!string.IsNullOrWhiteSpace(req.StartDate) &&
                !string.IsNullOrWhiteSpace(req.EndDate) &&
                DateTime.TryParseExact(
                    req.StartDate,
                    "dd-MMM-yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var startDate
                ) &&
                DateTime.TryParseExact(
                    req.EndDate,
                    "dd-MMM-yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var endDate
                ))
                {
                    startDate = startDate.Date;
                    endDate = endDate.Date.AddDays(1).AddTicks(-1);

                    customFilter = _ivwARPaymentService.CombineFiltersHelper(
                        customFilter,
                        f =>
                            f.ReceiptDateFromOperator.HasValue &&
                            f.ReceiptDateFromOperator.Value >= startDate &&
                            f.ReceiptDateFromOperator.Value <= endDate
                    )!;
                }
                return customFilter;
            }));
        }

        [HttpPost("GetListInvoiceNumberSingle")]
        public async Task<IActionResult> GetListInvoiceNumberSingle([FromBody] dtARPaymentSingle request)
        {
            return Ok(await _vwARPaymentSingleService.GetDataForDataTablesAsync(request, req =>
            {
                Expression<Func<vwARPaymentSingle, bool>> customFilter = f => true;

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
                    customFilter = _vwARPaymentSingleService.CombineFiltersHelper(
                        customFilter,
                        f =>
                            f.ReceiptDateFromCustomer.HasValue &&
                            f.ReceiptDateFromCustomer.Value >= start &&
                            f.ReceiptDateFromCustomer.Value <= end
                    )!;
                }

                return customFilter;
            }));
        }

        public class dtARPaymentSingle : DataTablesRequest
        {
            public string? StartDate { get; set; }
            public string? EndDate { get; set; }
        }

        public class dtARPayment : DataTablesRequest
        {
            public string? StartDate { get; set; }
            public string? EndDate { get; set; }
        }
    }
}
