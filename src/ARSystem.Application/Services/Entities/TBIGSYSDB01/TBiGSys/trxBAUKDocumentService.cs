using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Domain.Enums;
using ARSystem.Infrastructure.Data;
using ARSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Entities.TBIGSYSDB01.TBiGSys
{
    public class trxBAUKDocumentService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : BaseService<trxBAUKDocument>(unitOfWorkFactory, serviceProvider, applicationContext, ConnectionStringKey.TBIGSYSDB01_TBiGSys), ItrxBAUKDocumentService
    {
    }
}
