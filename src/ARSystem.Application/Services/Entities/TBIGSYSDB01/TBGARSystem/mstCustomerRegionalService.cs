using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Infrastructure.Data;

namespace ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem
{
    public class mstCustomerRegionalService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : BaseService<mstCustomerRegional>(unitOfWorkFactory, serviceProvider, applicationContext), ImstCustomerRegionalService
    {
    }
}
