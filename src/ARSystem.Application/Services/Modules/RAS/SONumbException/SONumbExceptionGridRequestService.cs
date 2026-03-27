using System.Linq.Expressions;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.SONumbException;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.RAS.SONumbException
{
    public class SONumbExceptionGridRequestService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : ISONumbExceptionGridRequestService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public async Task<IEnumerable<vwSONumbException>> GetList()
        {
            var vwSONumbException = serviceProvider.GetRequiredService<IvwSONumbExceptionService>();
            Expression<Func<vwSONumbException, bool>> customFilter = f => true;
            customFilter = vwSONumbException.CombineFiltersHelper(customFilter, f => f.CreatedBy == _user.UserId)!;
            var result = await vwSONumbException.GetListAsync(filter: customFilter).ConfigureAwait(false);
            return result.OrderByDescending(o => o.CreatedDate);
        }
    }
}
