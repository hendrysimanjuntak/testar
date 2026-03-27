using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.FIN.StopAccrue;
using ARSystem.API.Finance.Middleware;
using ARSystem.Domain.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using ARSystem.Domain.Models.ViewModels.PenaltyKeterlambatan;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;


namespace ARSystem.API.Finance.Areas.ARR.Controllers.PenaltyKeterlambatan
{
    [Area("ARD")]
    [SubArea("PenaltyKeterlambatan")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class HoldUnholdController(IvwHoldUnholdPenaltyService _IvwHoldUnholdPenaltyService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtHoldUnhold request)
        {
            return Ok(await _IvwHoldUnholdPenaltyService.GetDataForDataTablesAsync(request, req =>
            {
                Expression<Func<vwHoldUnholdPenalty, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.CompanyID))
                {
                    customFilter = _IvwHoldUnholdPenaltyService.CombineFiltersHelper(
                        customFilter,
                        f => f.CompanyID == req.CompanyID
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.CustomerID))
                {
                    customFilter = _IvwHoldUnholdPenaltyService.CombineFiltersHelper(
                        customFilter,
                        f => f.CustomerID == req.CustomerID
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.StatusID))
                {
                    customFilter = _IvwHoldUnholdPenaltyService.CombineFiltersHelper(
                        customFilter,
                        f => f.StatusID == req.StatusID
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.InvNo))
                {
                    customFilter = _IvwHoldUnholdPenaltyService.CombineFiltersHelper(
                        customFilter,
                        f => f.InvNo == req.InvNo
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.StartPeriod) &&
                    !string.IsNullOrWhiteSpace(req.EndPeriod))
                {
                    var start = DateTime.Parse(req.StartPeriod);
                    var end = DateTime.Parse(req.EndPeriod);

                    customFilter = _IvwHoldUnholdPenaltyService.CombineFiltersHelper(
                        customFilter,
                        f => f.CreatedDate >= start && f.CreatedDate <= end
                    )!;
                }

                return customFilter;
            }));
        }

        [HttpGet("{trxFinArrHoldUnholdID}")]
        public async Task<IActionResult> GetBytrxFinArrHoldUnholdID(int trxFinArrHoldUnholdID, IvwLogHoldUnholdService vwLogHoldUnholdService)
        {
            var result = await vwLogHoldUnholdService.GetListAsync(
                filter: f => f.trxHoldUndolID == trxFinArrHoldUnholdID
            ).ConfigureAwait(false);

            return Ok(result);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromForm] vmHoldUnhold data)
        {
            try
            {
                if (data == null || data.HoldUnholdList == null || !data.HoldUnholdList.Any())
                    return BadRequest("Data tidak boleh kosong.");

                foreach (var item in data.HoldUnholdList)
                {
                    item.Reason = data.Reason;
                    item.RequestType = data.RequestType;
                }
                //var result = await _IvwHoldUnholdPenaltyService.Create(data.HoldUnholdList);
                var result = await _IvwHoldUnholdPenaltyService.Create(data);


                return Ok(result).WithMessage(HttpContext, "Data has been successfully saved.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HoldUnhold.Create] Error: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "Terjadi kesalahan saat menyimpan data."
                });
            }
        }


        [HttpPut("Update")]
        public async Task<IActionResult> UpdateAsync([FromForm] vmHoldUnhold dataPost)
        {
            var result = await _IvwHoldUnholdPenaltyService.Update(dataPost);
            return Ok(result).WithMessage(HttpContext, "Data has been updated");
        }
    }
}
