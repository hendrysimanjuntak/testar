using ARSystem.API.Dashboard.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.Dashboard.ReportInvoice;
using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace ARSystem.API.Dashboard.Areas.Finance.Controllers.Report.ReportInvoice
{
    [ApiController]
    [Area("Dashboard")]
    [SubArea("Report")]
    [Route("api/[area]/[subarea]/[controller]")]
    public class GridController : ControllerBase
    {
        private readonly IvwReportInvoiceService _ivwReportInvoiceService;
        public GridController(IvwReportInvoiceService ivwReportInvoiceService)
        {
            _ivwReportInvoiceService = ivwReportInvoiceService;
        }

        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtReportInvoice request)
        {
            return Ok(await _ivwReportInvoiceService.GetDataForDataTablesAsync(request, req =>
            {
                Expression<Func<vwReportInvoice, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(req.CompanyInvoice))
                {
                    customFilter = _ivwReportInvoiceService.CombineFiltersHelper(
                        customFilter, f => f.CompanyInvoice == req.CompanyInvoice)!;
                }

                if (!string.IsNullOrWhiteSpace(req.CustomerInvoice))
                {
                    customFilter = _ivwReportInvoiceService.CombineFiltersHelper(
                        customFilter, f => f.CustomerInvoice == req.CustomerInvoice)!;
                }

                if (!string.IsNullOrWhiteSpace(req.InvoiceNumber))
                {
                    customFilter = _ivwReportInvoiceService.CombineFiltersHelper(
                        customFilter, f => f.InvoiceNumber == req.InvoiceNumber)!;
                }

                if (!string.IsNullOrWhiteSpace(req.StartDate) &&
                    !string.IsNullOrWhiteSpace(req.EndDate))
                {
                    var start = DateTime.Parse(req.StartDate);
                    var end = DateTime.Parse(req.EndDate);

                    customFilter = _ivwReportInvoiceService.CombineFiltersHelper(
                        customFilter,
                        f => f.CreatedDate >= start && f.CreatedDate <= end
                    )!;
                }

                return customFilter;
            }));
        }
    }
}
