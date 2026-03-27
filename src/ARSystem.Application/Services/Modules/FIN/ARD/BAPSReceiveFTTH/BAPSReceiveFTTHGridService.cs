using System.Globalization;
using System.Linq.Expressions;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceiveFTTH;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FIN.BAPSReceiveFTTH;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.ARD.BAPSReceiveFTTH
{
    public class BAPSReceiveFTTHGridService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IBAPSReceiveFTTHGridService
    {
        public async Task<IEnumerable<vwBAPSReceiveFTTH>> GetList(vmBAPSReceiveFTTHGrid filter)
        {

            var service = serviceProvider.GetRequiredService<IvwBAPSReceiveFTTHService>();
            Expression<Func<vwBAPSReceiveFTTH, bool>> customFilter = f => true;
            if (!string.IsNullOrWhiteSpace(filter.CompanyID))
            {
                customFilter = service.CombineFiltersHelper(customFilter, f => f.CompanyID.Contains(filter.CompanyID))!;
            }
            if (!string.IsNullOrWhiteSpace(filter.CustomerID))
            {
                customFilter = service.CombineFiltersHelper(customFilter, f => f.CustomerID.Contains(filter.CustomerID))!;
            }
            if (!string.IsNullOrWhiteSpace(filter.BAPSType))
            {
                customFilter = service.CombineFiltersHelper(customFilter, f => f.BAPSType == filter.BAPSType)!;
            }
            if (filter.SourceDataID != null)
            {
                customFilter = service.CombineFiltersHelper(customFilter, f => f.SourceDataID == filter.SourceDataID)!;
            }
            if (!string.IsNullOrWhiteSpace(filter.StartInvoicePeriod) && !string.IsNullOrWhiteSpace(filter.EndInvoicePeriod))
            {
                if (DateTime.TryParseExact(filter.StartInvoicePeriod, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startPeriod)
                    && DateTime.TryParseExact(filter.EndInvoicePeriod, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endPeriod))
                {
                    var startDate = startPeriod.Date;
                    var endDate = endPeriod.Date.AddDays(1);

                    customFilter = service.CombineFiltersHelper(customFilter,
                        f => f.StartInvoiceDate >= startDate &&
                             f.EndInvoiceDate < endDate)!;
                }
            }
            if (!string.IsNullOrWhiteSpace(filter.StartReceivedDate) && !string.IsNullOrWhiteSpace(filter.EndReceivedDate))
            {
                if (DateTime.TryParseExact(filter.StartReceivedDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startPeriod)
                    && DateTime.TryParseExact(filter.EndReceivedDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endPeriod))
                {
                    var startDate = startPeriod.Date;
                    var endDate = endPeriod.Date.AddDays(1);

                    customFilter = service.CombineFiltersHelper(customFilter,
                        f => f.ReceivedDate >= startDate &&
                             f.ReceivedDate < endDate)!;
                }
            }

            var result = await service.GetListAsync(filter: customFilter).ConfigureAwait(false);

            return result;
        }
    }
}
