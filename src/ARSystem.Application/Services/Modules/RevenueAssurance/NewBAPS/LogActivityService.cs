using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.HTBGDBS03;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS
{
    public class LogActivityService(
        IUnitOfWorkFactory unitOfWorkFactory,
        IServiceProvider serviceProvider,
        IApplicationContext applicationContext) : ILogActivityService
    {
        public async Task<List<ActivityHistoryDto>> GetARLogActivity(long trxARSONumberGroupID, string SONumber)
        {
            var uowAR = unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
            var uowHR = unitOfWorkFactory.Create(ConnectionStringKey.HTBGDBS03_HR_TBG);

            var logARActivityService = serviceProvider.GetRequiredService<IlogARActivityService>();
            var logARActivityHistoryService = serviceProvider.GetRequiredService<IlogARActivityHistoryService>();
            var mstARActivityStatusService = serviceProvider.GetRequiredService<ImstARActivityStatusService>();
            var mstARActivityService = serviceProvider.GetRequiredService<ImstARActivityService>();
            var mf_EmployeeService = serviceProvider.GetRequiredService<IMF_EMPLOYEEService>();

            try
            {
                var employees = await mf_EmployeeService
                    .GetListAsIQueryable(uowHR)
                    .Select(x => new
                    {
                        x.Employ_Id,
                        x.name
                    })
                    .ToListAsync();              

                var logARActivity = logARActivityService.GetListAsIQueryable(uowAR);
                var logARActivityHistory = logARActivityHistoryService.GetListAsIQueryable(uowAR);
                var mstARActivityStatus = mstARActivityStatusService.GetListAsIQueryable(uowAR);
                var mstARActivity = mstARActivityService.GetListAsIQueryable(uowAR);

                var query =
                    from a in logARActivity
                    join b in logARActivityHistory
                        on a.ID equals b.logARActivityID into histJoin
                    from b in histJoin.DefaultIfEmpty()

                    join c in mstARActivityStatus
                        on b.mstARActivityStatusID equals c.ID into statusJoin
                    from c in statusJoin.DefaultIfEmpty()

                    join d in mstARActivity
                        on c.mstARActivityID equals d.ID into actJoin
                    from d in actJoin.DefaultIfEmpty()

                    where a.SONumber == SONumber
                        && (b == null
                            || b.trxARSONumberGroupID == trxARSONumberGroupID
                            || b.trxARSONumberGroupID == null)

                    select new
                    {
                        a.SONumber,
                        b.trxARSONumberGroupID,
                        b.Remark,
                        Activity = (d.ActivityName ?? "") + " - " + (c.ActivityStatusName ?? ""),
                        b.CreatedDate,
                        CreatedBy = b.CreatedBy
                    };

                var rawResult = await query.ToListAsync();

                var result = rawResult.Select(x => new ActivityHistoryDto
                {
                    SONumber = x.SONumber,
                    TrxARSONumberGroupID = x.trxARSONumberGroupID,
                    Remark = x.Remark,
                    Activity = x.Activity,
                    CreatedDate = x.CreatedDate,
                    CreatedBy = employees.FirstOrDefault(e => e.Employ_Id == x.CreatedBy)?.name ?? "-"
                }).ToList();

                return result;
            }
            catch
            {
                throw;
            }
        }


        public class ActivityHistoryDto
        {
            public string SONumber { get; set; }
            public long? TrxARSONumberGroupID { get; set; }
            public string Remark { get; set; }
            public string Activity { get; set; }
            public DateTime? CreatedDate { get; set; }
            public string CreatedBy { get; set; }
        }

    }
}
