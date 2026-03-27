using ARSystem.Application.DTOs.FIN.BAPSReceiveFTTH;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceiveFTTH;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.ARD.BAPSReceiveFTTH
{
    public class BAPSReceiveFTTHSubmitService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IBAPSReceiveFTTHSubmitService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public async Task<List<trxBAPSReceiveFTTH>> Submit(trxBAPSReceiveFTTHDto data)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                await uow.BeginTransactionAsync().ConfigureAwait(false);

                var results = new List<trxBAPSReceiveFTTH>();
                var logHistory = new List<logARActivityHistory>();

                for (int i = 0; i < data.trxFTTHReconHeaderID.Count; i++)
                {
                    var headerID = data.trxFTTHReconHeaderID[i];

                    results.Add(new trxBAPSReceiveFTTH
                    {
                        trxFTTHReconHeaderID = headerID,
                        IsReceive = data.IsReceive,
                        mstPICATypeID = data.mstPICATypeID,
                        mstPICADetailID = data.mstPICADetailID,
                        Remarks = data.Remarks
                    });
                }

                var BAPSReceiveFTTH = serviceProvider.GetRequiredService<ItrxBAPSReceiveFTTHService>();
                await BAPSReceiveFTTH.AddBulkAsync(uow, results).ConfigureAwait(false);
                await uow.SaveChangesAsync().ConfigureAwait(false);

                //if (data.IsReceive == false)
                //{
                //    var ids = data.ListValidationID
                //        .Select(x => x.trxRABAPSValidationID)
                //        .ToList();

                //    await uow.Context.Set<trxARSONumberGroup>()
                //        .Where(x => ids.Contains(x.ID))
                //        .ExecuteUpdateAsync(setters => setters
                //            .SetProperty(x => x.mstARActivityStatusID, (int)ARStatus.RejectedFinance)
                //            .SetProperty(x => x.UpdatedBy, _user.UserId)
                //            .SetProperty(x => x.UpdatedDate, DateTime.Now)
                //        ).ConfigureAwait(false);
                //}
                //else
                //{
                //    var ids = data.ListValidationID
                //        .Select(x => x.trxRABAPSValidationID)
                //        .ToList();

                //    await uow.Context.Set<trxARSONumberGroup>()
                //        .Where(x => ids.Contains(x.ID))
                //        .ExecuteUpdateAsync(setters => setters
                //            .SetProperty(x => x.mstARActivityStatusID, (int)ARStatus.Received)
                //            .SetProperty(x => x.UpdatedBy, _user.UserId)
                //            .SetProperty(x => x.UpdatedDate, DateTime.Now)
                //        ).ConfigureAwait(false);
                //}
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
