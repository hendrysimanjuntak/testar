using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Infrastructure.Data;

namespace ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem
{
    public class mstDocumentCounterTemplatesService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : BaseService<mstDocumentCounterTemplates>(unitOfWorkFactory, serviceProvider, applicationContext), ImstDocumentCounterTemplatesService
    {
    }
}