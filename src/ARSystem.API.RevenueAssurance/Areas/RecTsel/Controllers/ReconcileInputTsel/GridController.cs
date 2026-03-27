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

namespace ARSystem.API.RevenueAssurance.Areas.RecTsel.Controllers.ReconcileInputTsel
{
    [Area("RecTsel")]
    [SubArea("ReconcileInputTsel")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class GridController : ControllerBase
    {
        private readonly IvwReconcileInputTselService _IvwReconcileInputTselService;
        private readonly IvwListSONumberReconcileInputTselService _IvwListSONumberReconcileInputTselService;
        //private readonly IvwDetailSONumberReconcileInputService _detailSONumberService;

        public GridController
        (
        IvwReconcileInputTselService reconcileInputService,
        IvwListSONumberReconcileInputTselService listSONumberReconcileInputService
        //IvwDetailSONumberReconcileInputService detailSONumberService
        )

        {
            _IvwReconcileInputTselService = reconcileInputService;
            _IvwListSONumberReconcileInputTselService = listSONumberReconcileInputService;
            //_detailSONumberService = detailSONumberService;
        }


        [HttpPost("")]
        public async Task<IActionResult> GetGrid([FromBody] dtGridReconcileInput request)
        {
            return Ok(await _IvwReconcileInputTselService.GetDataForDataTablesAsync(request, req =>
            {
                Expression<Func<vwReconcileInputTsel, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.CompanyInv))
                {
                    customFilter = _IvwReconcileInputTselService.CombineFiltersHelper(
                        customFilter,
                        f => f.CompanyInv == req.CompanyInv
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.CustomerInv))
                {
                    customFilter = _IvwReconcileInputTselService.CombineFiltersHelper(
                        customFilter,
                        f => f.CustomerInv == req.CustomerInv
                    )!;
                }

                if (req.RecurringYear.HasValue)
                {
                    customFilter = _IvwReconcileInputTselService.CombineFiltersHelper(
                        customFilter,
                        f => f.RecurringYear == req.RecurringYear.Value
                    )!;
                }

                if (req.Quarter.HasValue)
                {
                    customFilter = _IvwReconcileInputTselService.CombineFiltersHelper(
                        customFilter,
                        f => f.Quarter == req.Quarter.Value
                    )!;
                }

                if (req.ProductType.HasValue)
                {
                    customFilter = _IvwReconcileInputTselService.CombineFiltersHelper(
                        customFilter,
                        f => f.ProductType == req.ProductType.Value
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(req.BAPSType))
                {
                    customFilter = _IvwReconcileInputTselService.CombineFiltersHelper(
                        customFilter,
                        f => f.BAPSType == req.BAPSType
                    )!;
                }

                if (req.StartInvDate.HasValue && req.EndInvDate.HasValue)
                {
                    customFilter = _IvwReconcileInputTselService.CombineFiltersHelper(
                        customFilter,
                        f => f.StartInvDate >= req.StartInvDate && f.EndInvDate <= req.EndInvDate
                    )!;
                }

                if (req.StartRecDate.HasValue && req.EndRecDate.HasValue)
                {
                    customFilter = _IvwReconcileInputTselService.CombineFiltersHelper(
                        customFilter,
                        f => f.SubmitReconcileDate >= req.StartRecDate && f.SubmitReconcileDate <= req.EndRecDate
                    )!;
                }

                if (req.Batch != null)
                {
                    customFilter = _IvwReconcileInputTselService.CombineFiltersHelper(
                        customFilter,
                        f => f.Batch == req.Batch
                    )!;
                }

                if (req.ReconcileStatus != null)
                {
                    customFilter = _IvwReconcileInputTselService.CombineFiltersHelper(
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
            return Ok(await _IvwListSONumberReconcileInputTselService.GetDataForDataTablesAsync(
                request,
                _ => f => true
            ));
        }

        [HttpPost("DetailListSONumb")]
        public async Task<IActionResult> GetDetailListSONumber([FromBody] dtGridReconcileInput request)
        {
            return Ok(await _IvwReconcileInputTselService.GetDataForDataTablesAsync(
                request,
                _ => f => true
            ));
        }
    }
}
