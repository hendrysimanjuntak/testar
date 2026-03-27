using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.FIN.StopAccrue;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.ReconcileInput;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Extensions.DependencyInjection;


namespace ARSystem.API.RevenueAssurance.Areas.RecTsel.Controllers.ReconcileInput
{
    [Area("RecTsel")]
    [SubArea("ReconcileInput")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class GridController : ControllerBase
    {
        private readonly IvwReconcileInputService _IvwReconcileInputService;
        private readonly IvwListSONumberReconcileInputService _listSONumberReconcileInputService;
        private readonly IvwReconcileInputDetailService _IvwReconcileInputDetailService;
        //private readonly IvwDetailSONumberReconcileInputService _detailSONumberService;

        public GridController
        (
        IvwReconcileInputService reconcileService,
        IvwListSONumberReconcileInputService listSONumberReconcileInputService,
        IvwReconcileInputDetailService reconcileDetailService
        //IvwDetailSONumberReconcileInputService detailSONumberService
        )

        {
            _IvwReconcileInputService = reconcileService;
            _listSONumberReconcileInputService = listSONumberReconcileInputService;
            _IvwReconcileInputDetailService = reconcileDetailService;
        }


        [HttpPost("")]
        public async Task<IActionResult> GetGrid([FromBody] dtGridReconcileInput request)
        {
            return Ok(await _IvwReconcileInputService.GetDataForDataTablesAsync(request, req =>
            {
                Expression<Func<vwReconcileInput, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.CompanyInv))
                {
                    customFilter = _IvwReconcileInputService.CombineFiltersHelper(
                        customFilter,
                        f => f.CompanyInv == req.CompanyInv
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.CustomerInv))
                {
                    customFilter = _IvwReconcileInputService.CombineFiltersHelper(
                        customFilter,
                        f => f.CustomerInv == req.CustomerInv
                    )!;
                }

                if (req.RecurringYear.HasValue)
                {
                    customFilter = _IvwReconcileInputService.CombineFiltersHelper(
                        customFilter,
                        f => f.RecurringYear == req.RecurringYear.Value
                    )!;
                }

                if (req.Quarter.HasValue)
                {
                    customFilter = _IvwReconcileInputService.CombineFiltersHelper(
                        customFilter,
                        f => f.Quarter == req.Quarter.Value
                    )!;
                }

                if (req.ProductType.HasValue)
                {
                    customFilter = _IvwReconcileInputService.CombineFiltersHelper(
                        customFilter,
                        f => f.ProductType == req.ProductType.Value
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.BAPSType))
                {
                    customFilter = _IvwReconcileInputService.CombineFiltersHelper(
                        customFilter,
                        f => f.BAPSType == req.BAPSType
                    )!;
                }

                if (req.StartInvDate.HasValue && req.EndInvDate.HasValue)
                {
                    customFilter = _IvwReconcileInputService.CombineFiltersHelper(
                        customFilter,
                        f => f.StartInvDate >= req.StartInvDate && f.EndInvDate <= req.EndInvDate
                    )!;
                }

                if (req.StartRecDate.HasValue && req.EndRecDate.HasValue)
                {
                    customFilter = _IvwReconcileInputService.CombineFiltersHelper(
                        customFilter,
                        f => f.SubmitReconcileDate >= req.StartRecDate && f.SubmitReconcileDate <= req.EndRecDate
                    )!;
                }

                if (req.Batch != null)
                {
                    customFilter = _IvwReconcileInputService.CombineFiltersHelper(
                        customFilter,
                        f => f.Batch == req.Batch
                    )!;
                }

                if (req.ReconcileStatus != null)
                {
                    customFilter = _IvwReconcileInputService.CombineFiltersHelper(
                        customFilter,
                        f => f.ReconcileStatus == req.ReconcileStatus
                    )!;
                }

                return customFilter;
            }));
        }

        [HttpPost("ListSONumb")]
        public async Task<IActionResult> GetListSONumber([FromBody] dtGridReconcileInput request)
        {
            return Ok(await _listSONumberReconcileInputService.GetDataForDataTablesAsync(
                request,
                _ => f => true
            ));
        }

        [HttpPost("DetailListSONumb")]
        public async Task<IActionResult> GetDetailListSONumber([FromBody] dtGridReconcileInput request)
        {
            return Ok(await _IvwReconcileInputService.GetDataForDataTablesAsync(
                request,
                _ => f => true
            ));
        }

        
        [HttpGet("DetailGrid/{HeaderID}")]
        public async Task<IActionResult> GetDetailGridByID(int HeaderID)
        {
            return Ok(await _IvwReconcileInputDetailService.GetListAsync(filter: f => f.HeaderID == HeaderID, orderBy: o => o.OrderByDescending(o => o.CreatedDate)).ConfigureAwait(false));
        }
    }
}
