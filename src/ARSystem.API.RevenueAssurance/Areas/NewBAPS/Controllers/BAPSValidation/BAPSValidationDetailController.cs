using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidation;

using ARSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.BAPSValidation
{
    [Area("NewBAPS")]
    [SubArea("BapsValidation")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class BAPSValidationDetailController : ControllerBase
    {
        private readonly IBAPSValidationDetailService _bAPSValidationDetailService;
        private readonly IBAPSValidationAmountCalculationService _bAPSValidationAmountCalculationService;
        public BAPSValidationDetailController(IvwRABapsValidationDetailService vwRABapsValidationDetailService, IUnitOfWorkFactory unitOfWorkFactory, 
            IBAPSValidationDetailService bAPSValidationDetailService, IBAPSValidationAmountCalculationService bAPSValidationAmountCalculationService)
        {
            _bAPSValidationDetailService = bAPSValidationDetailService;
            _bAPSValidationAmountCalculationService = bAPSValidationAmountCalculationService;
        }

        [HttpPost("GetDetailBySONumber")]
        public async Task<IActionResult> GetDetailBySONumber(long TrxARSONumberGroupID)
        {
            return Ok(await _bAPSValidationDetailService.GetDetailBySONumber(TrxARSONumberGroupID));
        }

        [HttpPost("GetTotalAmount")]
        public async Task<IActionResult> GetTotalAmount([FromBody] GetTotalAmountRequest request)
        {
            return Ok(await _bAPSValidationAmountCalculationService.GetTotalAmount(
                request.CustomerId,
                request.StartDate,
                request.EndDate,
                request.InvoiceAmount,
                request.ServiceAmount,
                request.InstallationAmount,
                request.DropFODistance,
                request.ProductID,
                request.STIPID,
                request.ProrateFormulation
            ));
        }

        [HttpPost("GetDetailBasePrice")]
        public async Task<IActionResult> GetDetailBasePrice(string SONumber)
        {
            return Ok(await _bAPSValidationDetailService.GetDetailBasePrice(SONumber));
        }

        [HttpPost("GetDetailFO")]
        public async Task<IActionResult> GetDetailFO(string SONumber)
        {
            return Ok(await _bAPSValidationDetailService.GetDetailFO(SONumber));
        }

        [HttpPost("GetEditDetail")]
        public async Task<IActionResult> GetEditDetail(long trxARSONumberGroupID)
        {
            return Ok(await _bAPSValidationDetailService.GetEditDetail(trxARSONumberGroupID));
        }

        public class GetTotalAmountRequest
        {
            public string CustomerId { get; set; }
            public string StartDate { get; set; }
            public string EndDate { get; set; }
            public decimal InvoiceAmount { get; set; }
            public decimal ServiceAmount { get; set; }
            public decimal InstallationAmount { get; set; }
            public decimal DropFODistance { get; set; }
            public int ProductID { get; set; }
            public int STIPID { get; set; }
            public bool ProrateFormulation { get; set; }
        }
    }
}
