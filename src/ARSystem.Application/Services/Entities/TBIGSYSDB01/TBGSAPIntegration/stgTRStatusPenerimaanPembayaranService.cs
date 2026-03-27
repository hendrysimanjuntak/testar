using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGSAPIntegration;
using ARSystem.Domain.Enums;
using ARSystem.Infrastructure.Data;

namespace ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGSAPIntegration
{
    public class stgTRStatusPenerimaanPembayaranService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : BaseService<stgTRStatusPenerimaanPembayaran>(unitOfWorkFactory, serviceProvider, applicationContext, ConnectionStringKey.TBIGSYSDB01_TBGSAPIntegration), IstgTRStatusPenerimaanPembayaranService
    {
    }
}
