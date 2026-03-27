using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Domain.Enums;
using ARSystem.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Entities.TBIGSYSDB01.TBiGSys
{
    public class mstSTIPService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : BaseService<mstSTIP>(unitOfWorkFactory, serviceProvider, applicationContext, ConnectionStringKey.TBIGSYSDB01_TBiGSys), ImstSTIPService
    {
    }
}
