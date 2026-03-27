using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAUKReview;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS
{
    public class ActionListService(
        IUnitOfWorkFactory unitOfWorkFactory,
        IServiceProvider serviceProvider,
        IApplicationContext applicationContext) : IActionListService
    {
        public async Task<List<vwARActionList>> GetNextStepList(int currentActivityID, int moduleID)
        {
            using var uowAR = unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

            var vwARActionList = serviceProvider.GetRequiredService<IvwARActionListService>();

            var result = await vwARActionList.GetListAsIQueryable(uowAR)
                .Where(f => f.CurrentActivityID == currentActivityID && f.ModuleID == moduleID)
                .ToListAsync();

            return result;
        }

        //public async Task<List<vwARActionList>> GetStatusList(int currentActivityID, int moduleID)
        //{
        //    using var uowAR = unitOfWorkFactory.Create("TBIGSYSDB01_TBGARSystem");
        //    var vwARActionList = serviceProvider.GetRequiredService<IvwARActionListService>();
        //    var result = await vwARActionList.GetListAsIQueryable(uowAR)
        //        .Where(f => f.CurrentActivityID == currentActivityID && f.ModuleID == moduleID)
        //        .ToListAsync();
        //    return result;
        //}
    }
}
