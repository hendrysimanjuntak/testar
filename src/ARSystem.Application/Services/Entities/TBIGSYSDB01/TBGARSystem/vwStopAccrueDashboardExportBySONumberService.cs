using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Infrastructure.Data;

namespace ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem
{
    public class vwStopAccrueDashboardExportBySONumberService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : BaseService<vwStopAccrueDashboardExportBySONumber>(unitOfWorkFactory, serviceProvider, applicationContext), IvwStopAccrueDashboardExportBySONumberService
    {
    }
}
