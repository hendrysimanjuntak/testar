using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.HTBGDBS03;
using ARSystem.Application.Interfaces;
using ARSystem.Domain.Entities.HTBGDBS03.HR_TBG;
using ARSystem.Infrastructure.Data;
using ARSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBiGSys;

namespace ARSystem.Application.Services.Entities.TBIGSYSDB01.TBiGSys
{
    public class mstOrderService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : BaseService<mstOrder>(unitOfWorkFactory, serviceProvider, applicationContext, ConnectionStringKey.TBIGSYSDB01_TBiGSys), ImstOrderService
    {
    }
}
