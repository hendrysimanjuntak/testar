using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Application.Interfaces;
using ARSystem.Infrastructure.Data;
using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Application.Interfaces.Entities;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using ARSystem.Domain.Models;

namespace ARSystem.Application.Services.Modules.RAS.StopAccrue
{
    public class StopAccrueDirectorateService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IStopAccrueDirectorateService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public List<StopAccrueDirectorateDto> GetList()
        {
            var parameters = new DynamicParameters();
            var result = serviceProvider.GetRequiredService<IBaseService<StopAccrueDirectorateDto>>().ExecuteStoredProcedureQuery<StopAccrueDirectorateDto>("dbo.uspStopAccrueDirectorateList", parameters);
            if (_user.DepartmentCode == "DE000419")
            {
                return result.ToList();
            }
            else
            {
                return result.Where(x => x.DirectorateCode == _user.DirectorateCode).ToList();
            }
        }
    }
}
