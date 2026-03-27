using System.Globalization;
using System.Linq.Expressions;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.PrintInvoice;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FIN.PrintInvoice;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.ARD.PrintInvoice
{
    public class PrintInvoiceGridService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IPrintInvoiceGridService
    {

        public async Task<IEnumerable<vwPrintInvoiceGrid>> GetGrid(vmPrintInvoiceGrid filter)
        {
            var dataGrid = serviceProvider.GetRequiredService<IvwPrintInvoiceGridService>();
            Expression<Func<vwPrintInvoiceGrid, bool>> customFilter = f => true;

            if (!string.IsNullOrWhiteSpace(filter.InvoiceStatus))
            {
                customFilter = dataGrid.CombineFiltersHelper(customFilter, f => f.InvoiceStatus == filter.InvoiceStatus)!;
            }
            
            if (!string.IsNullOrWhiteSpace(filter.CompanyInvoice))
            {
                customFilter = dataGrid.CombineFiltersHelper(customFilter, f => f.CompanyInvoice == filter.CompanyInvoice)!;
            }

            if (!string.IsNullOrWhiteSpace(filter.StartDateInvoice) && !string.IsNullOrWhiteSpace(filter.EndDateInvoice))
            {
                if (DateTime.TryParseExact(filter.StartDateInvoice, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startPeriod)
                    && DateTime.TryParseExact(filter.EndDateInvoice, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endPeriod))
                {
                    var startDate = startPeriod.Date;
                    var endDate = endPeriod.Date.AddDays(1);

                    customFilter = dataGrid.CombineFiltersHelper(customFilter,
                        f => f.InvoiceDate >= startDate &&
                             f.InvoiceDate < endDate)!;
                }
            }

            if (filter.IsTelco != null)
            {
                customFilter = dataGrid.CombineFiltersHelper(customFilter, f => f.IsTelco == filter.IsTelco)!;
            }

            if (!string.IsNullOrWhiteSpace(filter.InvoiceTermType))
            {
                customFilter = dataGrid.CombineFiltersHelper(customFilter, f => f.InvoiceTermType == filter.InvoiceTermType)!;
            }

            if (!string.IsNullOrWhiteSpace(filter.CustomerInvoice))
            {
                customFilter = dataGrid.CombineFiltersHelper(customFilter, f => filter.CustomerInvoice == f.CustomerInvoice)!;
            }

            if (!string.IsNullOrWhiteSpace(filter.InvoiceNumber))
            {
                customFilter = dataGrid.CombineFiltersHelper(customFilter, f => f.InvoiceNumber.Contains(filter.InvoiceNumber))!;
            }

            if (filter.InvoiceNumberList != null && filter.InvoiceNumberList.Any())
            {
                customFilter = dataGrid.CombineFiltersHelper(
                    customFilter,
                    f => filter.InvoiceNumberList.Contains(f.InvoiceNumber)
                )!;
            }

            var result = await dataGrid.GetListAsync(filter: customFilter).ConfigureAwait(false);
            return result;
        }

        public async Task<IEnumerable<vwPrintInvoiceGrid>> GetDataPrintInvoice(vmPrintInvoiceGrid filter)
        {
            var vwGridService = serviceProvider.GetRequiredService<IvwPrintInvoiceGridService>();
            var dataInvoice = await vwGridService.GetListAsync(x => filter.ListID.Contains(x.ID)).ConfigureAwait(false);

            return dataInvoice;
        }
    }
}
