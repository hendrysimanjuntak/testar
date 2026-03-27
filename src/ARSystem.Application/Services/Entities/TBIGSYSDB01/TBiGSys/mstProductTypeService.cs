using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Domain.Enums;
using ARSystem.Infrastructure.Data;

namespace ARSystem.Application.Services.Entities.TBIGSYSDB01.TBiGSys
{
    public class mstProductTypeService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : BaseService<mstProductType>(unitOfWorkFactory, serviceProvider, applicationContext, ConnectionStringKey.TBIGSYSDB01_TBiGSys), ImstProductTypeService
    {
    }
}
