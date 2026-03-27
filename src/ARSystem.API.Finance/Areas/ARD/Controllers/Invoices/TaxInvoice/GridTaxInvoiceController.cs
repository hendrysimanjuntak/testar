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
using Azure.Core;

namespace ARSystem.API.Finance.Areas.ARD.Controllers.Invoices.TaxInvoice
{
    [Area("ARD")]
    [SubArea("Invoices")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]

    public class GridTaxInvoiceController(IvwARDTaxInvoiceService _IvwARDTaxInvoiceService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> GetGrid([FromBody] dtTaxInvoice filter)
        {

            return Ok(await _IvwARDTaxInvoiceService.GetDataForDataTablesAsync(filter, fil =>
            {
                Expression<Func<vwARDTaxInvoice, bool>> customFilter = f => true;

                if (!string.IsNullOrWhiteSpace(fil.InvoiceNumber))
                {
                    customFilter = _IvwARDTaxInvoiceService.CombineFiltersHelper(
                        customFilter,
                        f => f.InvoiceNumber == fil.InvoiceNumber
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(fil.TaxInvoiceNumber))
                {
                    customFilter = _IvwARDTaxInvoiceService.CombineFiltersHelper(
                        customFilter,
                        f => f.TaxInvoiceNumber == fil.TaxInvoiceNumber
                    )!;
                }

                if (!string.IsNullOrWhiteSpace(fil.StatusApprovalID.ToString()))
                {
                    customFilter = _IvwARDTaxInvoiceService.CombineFiltersHelper(
                        customFilter,
                        f => f.StatusApprovalID == fil.StatusApprovalID
                    )!;
                }
                if (fil.DateFrom.HasValue && fil.DateTo.HasValue)
                {
                    var start = fil.DateFrom;
                    var end = fil.DateTo;

                    customFilter = _IvwARDTaxInvoiceService.CombineFiltersHelper(
                        customFilter,
                        f =>
                            f.CreatedDate <= end &&
                            f.CreatedDate >= start
                    )!;
                }
                if (!string.IsNullOrWhiteSpace(fil.DateFromString) && !string.IsNullOrWhiteSpace(fil.DateToString))
                {
                    var start = pToSqlDateTime(fil.DateFromString);
                    var end = pToSqlDateTime(fil.DateToString);

                    customFilter = _IvwARDTaxInvoiceService.CombineFiltersHelper(
                        customFilter,
                        f =>
                            f.CreatedDate.Date <= end &&
                            f.CreatedDate.Date >= start
                            ||
                            f.CreatedDate <= end &&
                            f.CreatedDate >= start
                    )!;
                }
                return customFilter;
            }));
        }

        #region Private
        private DateTime pToSqlDateTime(string date)
        {
            var result = DateTime.ParseExact(
            date,
            "dd-MM-yyyy",
            CultureInfo.InvariantCulture
            );
            return result;
        }

        #endregion
    }
}
