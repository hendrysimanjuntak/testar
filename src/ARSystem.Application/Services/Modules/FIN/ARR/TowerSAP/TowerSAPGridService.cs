using System.Globalization;
using System.Linq.Expressions;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.TowerSAP;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FIN.TowerSAP;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.TowerSAP
{
    public class TowerSAPGridService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : ITowerSAPGridService
    {

        public async Task<IEnumerable<vwTowerSAP>> GetGrid(vmTowerSAP filter)
        {
            var dataGrid = serviceProvider.GetRequiredService<IvwTowerSAPService>();
            Expression<Func<vwTowerSAP, bool>> customFilter = f => true;

            if (filter.mstARActivityStatusID != null)
            {
                customFilter = dataGrid.CombineFiltersHelper(customFilter, f => f.mstARActivityStatusID == filter.mstARActivityStatusID)!;
            }

            if (!string.IsNullOrWhiteSpace(filter.CompanyInvoiceID))
            {
                customFilter = dataGrid.CombineFiltersHelper(customFilter, f => f.CompanyInvoiceID == filter.CompanyInvoiceID)!;
            }

            if (!string.IsNullOrWhiteSpace(filter.CustomerInvoiceID))
            {
                customFilter = dataGrid.CombineFiltersHelper(customFilter, f => f.CustomerInvoiceID == filter.CustomerInvoiceID)!;
            }

            if (!string.IsNullOrWhiteSpace(filter.StartPaidDate) && !string.IsNullOrWhiteSpace(filter.EndPaidDate))
            {
                if (DateTime.TryParseExact(filter.StartPaidDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startPeriod)
                    && DateTime.TryParseExact(filter.EndPaidDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endPeriod))
                {
                    var startDate = startPeriod.Date;
                    var endDate = endPeriod.Date.AddDays(1);

                    customFilter = dataGrid.CombineFiltersHelper(customFilter,
                        f => f.ReceivePaymentDate >= startDate &&
                             f.ReceivePaymentDate < endDate)!;
                }
            }

            if (!string.IsNullOrWhiteSpace(filter.InvoiceNumber))
            {
                customFilter = dataGrid.CombineFiltersHelper(customFilter, f => f.InvoiceNumber.Contains(filter.InvoiceNumber))!;
            }

            var result = await dataGrid.GetListAsync(filter: customFilter).ConfigureAwait(false);
            return result;
        }

        //public async Task<IEnumerable<vwTowerSAP>> GetDataPrintInvoice(vmTowerSAP filter)
        //{
        //    var vwGridService = serviceProvider.GetRequiredService<IvwTowerSAPService>();
        //    var dataInvoice = await vwGridService.GetListAsync(x => filter.ListID.Contains(x.ID)).ConfigureAwait(false);

        //    return dataInvoice;
        //}
    }
}
