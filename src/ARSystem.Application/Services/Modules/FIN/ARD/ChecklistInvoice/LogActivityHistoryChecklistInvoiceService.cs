using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.HTBGDBS03;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.ChecklistInvoice;
using ARSystem.Domain.Enums;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;


namespace ARSystem.Application.Services.Modules.FIN.ARD.ChecklistInvoice
{
    public class LogActivityHistoryChecklistInvoiceService(IUnitOfWorkFactory unitOfWorkFactory,
        IServiceProvider serviceProvider,
        IApplicationContext applicationContext) : ILogActivityHistoryChecklistInvoiceService
    {
        public async Task<List<ActivityHistoryChecklistInvoiceDto>> GetLogActivityHistory(long trxInvoiceHeaderID)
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
                    .GetListAsIQueryable(uowHR).AsNoTracking()
                    .Select(x => new
                    {
                        x.Employ_Id,
                        x.name
                    })
                    .ToListAsync();

                var logARActivity = logARActivityService.GetListAsIQueryable(uowAR).AsNoTracking();
                var logARActivityHistory = logARActivityHistoryService.GetListAsIQueryable(uowAR).AsNoTracking();
                var mstARActivityStatus = mstARActivityStatusService.GetListAsIQueryable(uowAR).AsNoTracking();
                var mstARActivity = mstARActivityService.GetListAsIQueryable(uowAR).AsNoTracking();
                var query =
                    from a in logARActivity
                    join b in logARActivityHistory
                        on a.ID equals b.logARActivityID
                    join c in mstARActivityStatus
                        on b.mstARActivityStatusID equals c.ID
                    join d in mstARActivity
                        on c.mstARActivityID equals d.ID
                    where b.trxInvoiceID == trxInvoiceHeaderID
                    group new { b, c, d } by new
                    {
                        b.trxInvoiceID,
                        b.mstARActivityStatusID
                    }
                    into g
                    select new
                    {
                        trxInvoiceID = g.Key.trxInvoiceID,
                        MstARActivityStatusID = g.Key.mstARActivityStatusID,

                        Remark = g.Min(x => x.b.Remark),

                        Activity =
                            (g.Min(x => x.d.ActivityName) ?? "") + " - " +
                            (g.Min(x => x.c.ActivityStatusName) ?? ""),

                        CreatedDate = g.Min(x => x.b.CreatedDate),
                        CreatedBy = g.Min(x => x.b.CreatedBy)
                    };

                var rawResult = await query.ToListAsync();

                var result = rawResult.Select(x => new ActivityHistoryChecklistInvoiceDto
                {
                    trxInvoiceID = x.trxInvoiceID,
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
        public class ActivityHistoryChecklistInvoiceDto
        {
            public long? trxInvoiceID { get; set; }
            public string Remark { get; set; }
            public string Activity { get; set; }
            public DateTime? CreatedDate { get; set; }
            public string CreatedBy { get; set; }
        }
    }


}
