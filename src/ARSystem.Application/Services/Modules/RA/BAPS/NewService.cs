using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RA.BAPS;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.RA.BAPS
{
    public class NewService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider) : INewService
    {
        //serviceProvider.GetRequiredService<Interfaces.Entities.TBGAPPHFIRE141.TBGTaskScheduler.ITickerService>().GetListAsync();
        public Task<IEnumerable<mstStopAccrueStatus>> GetStopAccrueStatusList()
        {
            //var statusService = serviceProvider.GetRequiredService<ImstFINStopAccrueStatusService>();
            //return statusService.GetListAsync();

            //Bla bla other kebutuhan
            // Perhitungan, call event, worker, scheduler, etc
            return serviceProvider.GetRequiredService<ImstStopAccrueStatusService>().GetListAsync();
        }
    }


    //public class NewService : INewService
    //{
    //    private readonly IUnitOfWorkFactory _unitOfWorkFactory;
    //    private readonly IServiceProvider _serviceProvider;

    //    private readonly ImstFINStopAccrueStatusService _statusService;

    //    public NewService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, ImstFINStopAccrueStatusService statusService) 
    //    {
    //        _serviceProvider = serviceProvider;
    //        _unitOfWorkFactory = unitOfWorkFactory;
    //        _statusService = statusService;
    //    }

    //    //serviceProvider.GetRequiredService<Interfaces.Entities.TBGAPPHFIRE141.TBGTaskScheduler.ITickerService>().GetListAsync();
    //    public Task<IEnumerable<mstFINStopAccrueStatus>> GetList()
    //    {
    //        return _statusService.GetListAsync();
    //    }
    //}
}
