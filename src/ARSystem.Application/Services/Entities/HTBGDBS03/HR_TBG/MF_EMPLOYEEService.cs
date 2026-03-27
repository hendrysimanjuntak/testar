using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.HTBGDBS03.HR_TBG;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.HTBGDBS03;
using ARSystem.Domain.Enums;

namespace ARSystem.Application.Services.Entities.HTBGDBS03.HR_TBG
{
    public class MF_EMPLOYEEService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : BaseService<MF_EMPLOYEE>(unitOfWorkFactory, serviceProvider, applicationContext, ConnectionStringKey.HTBGDBS03_HR_TBG), IMF_EMPLOYEEService
    {
    }
}
