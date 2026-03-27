using System.Linq.Expressions;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.TowerSAP;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.ARR.TowerSAP
{
    public class TowerSAPDetailService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider) : ITowerSAPDetailService
    {
        public async Task<IEnumerable<vwTowerSAPDetail>> GetData(long ID)
        {
            var service = serviceProvider.GetRequiredService<IvwTowerSAPDetailService>();

            Expression<Func<vwTowerSAPDetail, bool>> customFilter = f => true;
            customFilter = service.CombineFiltersHelper(customFilter, f => f.ID == ID)!;

            var result = await service.GetListAsync(filter: customFilter).ConfigureAwait(false);

            return result;
        }
    }
}
