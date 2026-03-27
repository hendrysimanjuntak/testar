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
using System;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.Invoices.TaxInvoice
{
    [Area("ARD")]
    [SubArea("Invoices")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class GridTaxInvoiceLogApprovalController(IvwARDTaxInvoiceLogApprovalService _IvwARDTaxInvoiceLogApprovalService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtTaxInvoice filter)
        {
            return Ok(await _IvwARDTaxInvoiceLogApprovalService.GetDataForDataTablesAsync(filter, fil =>
            {
                Expression<Func<vwARDTaxInvoiceLogApproval, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(fil.TaxInvoiceIDString))
                {
                    customFilter = _IvwARDTaxInvoiceLogApprovalService.CombineFiltersHelper(
                        customFilter,
                        f => f.TaxInvoiceID == long.Parse(fil.TaxInvoiceIDString)
                    )!;
                }
                return customFilter;
            }));
        }
    }
}
