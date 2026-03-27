using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Infrastructure.Data;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem
{
    public class trxRAFTTHHomepassVerificationHeaderService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : BaseService<trxRAFTTHHomepassVerificationHeader>(unitOfWorkFactory, serviceProvider, applicationContext), ItrxRAFTTHHomepassVerificationHeaderService
    {
    }
}
