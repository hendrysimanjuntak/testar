using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Application.Interfaces;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Infrastructure.Data;
using ARSystem.Domain.Enums;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.Services.Entities.TBIGSYSDB01.TBiGSys
{
    public class mstCustomerService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : BaseService<mstCustomer>(unitOfWorkFactory, serviceProvider, applicationContext, ConnectionStringKey.TBIGSYSDB01_TBiGSys), ImstCustomerService
    {
    }
}
