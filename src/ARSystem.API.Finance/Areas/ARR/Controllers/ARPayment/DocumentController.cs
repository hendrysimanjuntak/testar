using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ARPayment;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace ARSystem.API.Finance.Areas.ARR.Controllers.ARPayment
{
    [Area("ARR")]
    [SubArea("ARPayment")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly IvwDocumentPaymentService _vwDocumentPaymentService;
        private readonly IARPaymentDocumentService _iARPaymentDocumentService;
        public DocumentController(
            IvwDocumentPaymentService ivwDocumentPaymentService,
            IARPaymentDocumentService iARPaymentDocumentService)
        {
            _vwDocumentPaymentService = ivwDocumentPaymentService;
            _iARPaymentDocumentService = iARPaymentDocumentService;
        }

        [HttpPost("GetDucumentPaymentList")]
        public async Task<IActionResult> GetDucumentPaymentList([FromBody] dtDocumentPayment request)
        {
            return Ok(await _vwDocumentPaymentService.GetDataForDataTablesAsync(request, req =>
            {
                Expression<Func<vwDocumentPayment, bool>> customFilter = f => true;
                //if (req.InvoiceID.HasValue)
                //{
                //    customFilter = _vwDocumentPaymentService.CombineFiltersHelper(
                //        customFilter, f => f.InvoiceID == req.InvoiceID)!;
                //}

                if (!string.IsNullOrWhiteSpace(req.CompanyID))
                {
                    customFilter = _vwDocumentPaymentService.CombineFiltersHelper(
                        customFilter, f => f.CompanyID == req.CompanyID)!;
                }
                return customFilter;
            }));
        }

        [HttpGet("GetDocumentReceipt")]
        public async Task<IActionResult> GetDocumentReceipt(long InvoiceID)
        {
            return Ok(await _iARPaymentDocumentService.GetDocumentReceipt(InvoiceID));
        }

        public class dtDocumentPayment : DataTablesRequest
        {
            public long? InvoiceID { get; set; }
            public string? CompanyID { get; set; }
        }
    }
}
