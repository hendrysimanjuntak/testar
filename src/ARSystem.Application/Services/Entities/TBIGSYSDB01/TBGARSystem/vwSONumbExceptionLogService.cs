using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Infrastructure.Data;

namespace ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem
{
    public class vwSONumbExceptionLogService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : BaseService<vwSONumbExceptionLog>(unitOfWorkFactory, serviceProvider, applicationContext), IvwSONumbExceptionLogService
    {
    }
}
