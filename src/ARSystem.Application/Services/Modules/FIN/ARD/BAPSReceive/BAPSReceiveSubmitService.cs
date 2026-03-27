using ARSystem.Application.DTOs.FIN.BAPSReceive;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceive;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.ARD.BAPSReceive
{
    public class BAPSReceiveSubmitService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IBAPSReceiveSubmitService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public async Task<List<trxBAPSReceive>> Submit(trxBAPSReceiveDto data)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                await uow.BeginTransactionAsync().ConfigureAwait(false);
                //var temp = serviceProvider.GetRequiredService<ItempBAPSReceiveProcessService>();
                //await temp.BulkInsertOrUpdateAsync(uow, data.ListValidationID).ConfigureAwait(false);
                //await uow.SaveChangesAsync().ConfigureAwait(false);
                //await uow.CommitAsync().ConfigureAwait(false);

                var results = new List<trxBAPSReceive>();
                var logHistory = new List<logARActivityHistory>();

                for (int i = 0; i < data.ListValidationID.Count; i++)
                {
                    var validationId = data.ListValidationID[i].trxRABAPSValidationID;
                    var logId = data.logARActivityID[i];

                    results.Add(new trxBAPSReceive
                    {
                        trxRABAPSValidationID = validationId,
                        IsReceive = data.IsReceive,
                        mstPICATypeID = data.mstPICATypeID,
                        mstPICADetailID = data.mstPICADetailID,
                        Remarks = data.Remarks
                    });

                    logHistory.Add(new logARActivityHistory
                    {
                        logARActivityID = logId,
                        trxARSONumberGroupID = validationId,
                        Remark = data.IsReceive ? "Received" : "Rejected Finance",
                        mstARActivityStatusID = data.IsReceive ?
                            (int)ARStatus.Received :
                            (int)ARStatus.RejectedFinance
                    });
                }

                var bapsReceive = serviceProvider.GetRequiredService<ItrxBAPSReceiveService>();
                var logARHistory = serviceProvider.GetRequiredService<IlogARActivityHistoryService>();
                var bapsValidation = serviceProvider.GetRequiredService<ItrxRABAPSValidationService>();
                await bapsReceive.AddBulkAsync(uow, results).ConfigureAwait(false);
                await logARHistory.AddBulkAsync(uow, logHistory).ConfigureAwait(false);
                await uow.SaveChangesAsync().ConfigureAwait(false);

                if (data.IsReceive == false)
                {
                    var ids = data.ListValidationID
                        .Select(x => x.trxRABAPSValidationID)
                        .ToList();

                    await uow.Context.Set<trxARSONumberGroup>()
                        .Where(x => ids.Contains(x.ID))
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(x => x.mstARActivityStatusID, (int)ARStatus.RejectedFinance)
                            .SetProperty(x => x.UpdatedBy, _user.UserId)
                            .SetProperty(x => x.UpdatedDate, DateTime.Now)
                        ).ConfigureAwait(false);
                }
                else
                {
                    var ids = data.ListValidationID
                        .Select(x => x.trxRABAPSValidationID)
                        .ToList();

                    await uow.Context.Set<trxARSONumberGroup>()
                        .Where(x => ids.Contains(x.ID))
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(x => x.mstARActivityStatusID, (int)ARStatus.Received)
                            .SetProperty(x => x.UpdatedBy, _user.UserId)
                            .SetProperty(x => x.UpdatedDate, DateTime.Now)
                        ).ConfigureAwait(false);
                }
                await uow.SaveChangesAsync().ConfigureAwait(false);
                await uow.CommitAsync().ConfigureAwait(false);

                return results;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw;
            }
        }
    }
}
