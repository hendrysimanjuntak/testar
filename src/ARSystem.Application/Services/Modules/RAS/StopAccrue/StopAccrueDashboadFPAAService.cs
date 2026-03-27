using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Infrastructure.Data;
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.RAS.StopAccrue
{
    public class StopAccrueDashboadFPAAService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IStopAccrueDashboardFPAAService
    {
        public List<DashboardFPAADto> GetList()
        {
            var parameters = new DynamicParameters();
            var result = serviceProvider.GetRequiredService<IBaseService<DashboardFPAADto>>().ExecuteStoredProcedureQuery<DashboardFPAADto>("dbo.uspStopAccrueDashboardFPAA", parameters);
            return result.ToList();
        }
    }
}
