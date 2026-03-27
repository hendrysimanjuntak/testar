using System.Globalization;
using System.Linq.Expressions;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.CreateInvoice;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FIN.CreateInvoice;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.ARD.CreateInvoice
{
    public class CreateInvoiceGridService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : ICreateInvoiceGridService
    {

        public async Task<IEnumerable<vwInvoiceSONumberList>> GetListSONumber(vmCreateInvoiceGrid filter)
        {
            var dataListSONumber = serviceProvider.GetRequiredService<IvwInvoiceSONumberListService>();
            Expression<Func<vwInvoiceSONumberList, bool>> customFilter = f => true;
            if (!string.IsNullOrWhiteSpace(filter.mstCompanyInvoiceID))
            {
                customFilter = dataListSONumber.CombineFiltersHelper(customFilter, f => f.mstCompanyInvoiceID == filter.mstCompanyInvoiceID)!;
            }
            if (!string.IsNullOrWhiteSpace(filter.mstCustomerInvoiceID))
            {
                customFilter = dataListSONumber.CombineFiltersHelper(customFilter, f => f.mstCustomerInvoiceID == filter.mstCustomerInvoiceID)!;
            }
            if (!string.IsNullOrWhiteSpace(filter.Product))
            {
                customFilter = dataListSONumber.CombineFiltersHelper(customFilter, f => f.Product == filter.Product)!;
            }
            if (!string.IsNullOrWhiteSpace(filter.BapsType))
            {
                customFilter = dataListSONumber.CombineFiltersHelper(customFilter, f => f.BapsType == filter.BapsType)!;
            }
            if (!string.IsNullOrWhiteSpace(filter.StartDateInvoice) && !string.IsNullOrWhiteSpace(filter.EndDateInvoice))
            {
                if (DateTime.TryParseExact(filter.StartDateInvoice, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startPeriod)
                    && DateTime.TryParseExact(filter.EndDateInvoice, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endPeriod))
                {
                    var startDate = startPeriod.Date;
                    var endDate = endPeriod.Date.AddDays(1);

                    customFilter = dataListSONumber.CombineFiltersHelper(customFilter,
                        f => f.StartDateInvoice >= startDate &&
                             f.EndDateInvoice < endDate)!;
                }
            }
            if (!string.IsNullOrWhiteSpace(filter.InvoiceTermType))
            {
                customFilter = dataListSONumber.CombineFiltersHelper(customFilter, f => f.InvoiceTermType == filter.InvoiceTermType)!;
            }
            if (!string.IsNullOrWhiteSpace(filter.Currency))
            {
                customFilter = dataListSONumber.CombineFiltersHelper(customFilter, f => f.Currency == filter.Currency)!;
            }
            if (!string.IsNullOrWhiteSpace(filter.PPHType))
            {
                customFilter = dataListSONumber.CombineFiltersHelper(customFilter, f => filter.PPHType.Contains(f.PPHType))!;
            }
            if (filter.IsLossPPN.HasValue)
            {
                customFilter = dataListSONumber.CombineFiltersHelper(customFilter, f => f.IsLossPPN == filter.IsLossPPN)!;
            }
            if (!string.IsNullOrWhiteSpace(filter.BAPSNumber))
            {
                customFilter = dataListSONumber.CombineFiltersHelper(customFilter, f => f.BAPSNumber == filter.BAPSNumber)!;
            }
            if (!string.IsNullOrWhiteSpace(filter.PONumber))
            {
                customFilter = dataListSONumber.CombineFiltersHelper(customFilter, f => f.PONumber == filter.PONumber)!;
            }

            var result = await dataListSONumber.GetListAsync(filter: customFilter).ConfigureAwait(false);
            return result;
        }
    }
}
