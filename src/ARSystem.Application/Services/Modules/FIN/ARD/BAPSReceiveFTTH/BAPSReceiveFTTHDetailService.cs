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
    public class BAPSReceiveFTTHDetailService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IBAPSReceiveFTTHDetailService
    {
        public async Task<IEnumerable<vwBAPSReceiveFTTHDetail>> GetList(vmBAPSReceiveFTTHGrid filter)
        {

            var service = serviceProvider.GetRequiredService<IvwBAPSReceiveFTTHDetailService>();

            Expression<Func<vwBAPSReceiveFTTHDetail, bool>> customFilter = f => true;
            if (filter.ID != null)
            {
                customFilter = service.CombineFiltersHelper(customFilter, f => f.ID == filter.ID)!;
            }
            var result = await service.GetListAsync(filter: customFilter).ConfigureAwait(false);

            return result;
        }
    }
}
