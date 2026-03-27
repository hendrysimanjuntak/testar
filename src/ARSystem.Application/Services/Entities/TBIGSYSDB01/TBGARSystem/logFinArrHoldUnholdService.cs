using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Infrastructure.Data;

namespace ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem
{
    public class logFinArrHoldUnholdService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : BaseService<logFinArrHoldUnhold>(unitOfWorkFactory, serviceProvider, applicationContext), IlogFinArrHoldUnholdService

    {
    }
}
