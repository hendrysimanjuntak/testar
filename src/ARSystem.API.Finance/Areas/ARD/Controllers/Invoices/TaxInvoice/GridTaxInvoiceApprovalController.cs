using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Mvc;
using ARSystem.API.Finance.Middleware;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.Invoices.TaxInvoice;
using ARSystem.Domain.Interfaces;
using ARSystem.Domain.Models.ViewModels;
using ARSystem.Domain.Models.ViewModels.Invoices.TaxInvoice;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables.FIN.Invoices.TaxInvoice;
using System.Globalization;
using ARSystem.Domain.Models.Datatables;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.Invoices.TaxInvoice
{
    [Area("ARD")]
    [SubArea("Invoices")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class GridTaxInvoiceApprovalController(IvwARDTaxInvoiceApprovalService _IvwARDTaxInvoiceApprovalService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtTaxInvoice filter)
        {
            return Ok(await _IvwARDTaxInvoiceApprovalService.GetDataForDataTablesAsync(filter, fil =>
            {
                Expression<Func<vwARDTaxInvoiceApproval, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(fil.InvoiceNumber))
                {
                    customFilter = _IvwARDTaxInvoiceApprovalService.CombineFiltersHelper(
                        customFilter,
                        f => f.InvoiceNumber == fil.InvoiceNumber
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(fil.TaxInvoiceNumber))
                {
                    customFilter = _IvwARDTaxInvoiceApprovalService.CombineFiltersHelper(
                        customFilter,
                        f => f.TaxInvoiceNumber == fil.TaxInvoiceNumber
                    )!;
                }
                return customFilter;
            }));
        }
    }
}
