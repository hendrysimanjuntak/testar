using ARSystem.Application.DTOs.FIN.TowerSAP;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.TowerSAP;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.ARR.TowerSAP
{
    public class TowerSAPReOpenService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : ITowerSAPReOpenService
    {
        private readonly CurrentUser _user = applicationContext.User;
        private readonly DateTime _dtNow = DateTime.Now;
        public async Task<trxTowerSAPReOpen> ReOpen(trxTowerSAPDto data)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                await uow.BeginTransactionAsync().ConfigureAwait(false);
                var reOpenService = serviceProvider.GetRequiredService<ItrxTowerSAPReOpenService>();
                var logARHistoryService = serviceProvider.GetRequiredService<IlogARActivityHistoryService>();
                var invTowerService = serviceProvider.GetRequiredService<ItrxInvoiceTowerService>();
                var soNumberGroupService = serviceProvider.GetRequiredService<ItrxARSONumberGroupService>();
                var logARService = serviceProvider.GetRequiredService<IlogARActivityService>();

                var result = pMappingData(data);
                await reOpenService.AddAsync(uow, result).ConfigureAwait(false);
                await uow.SaveChangesAsync().ConfigureAwait(false);

                var trxInvoiceTower = await invTowerService.GetListAsync(x => x.trxInvoiceID == data.trxInvoiceID).ConfigureAwait(false);
                var idSONumb = trxInvoiceTower.Select(x => x.trxARSONumberGroupID).Distinct().ToList();

                if (data.trxInvoiceID > 0)
                {
                    await uow.Context.Set<trxInvoice>()
                            .Where(x => x.ID == data.trxInvoiceID)
                            .ExecuteUpdateAsync(setters => setters
                                .SetProperty(x => x.mstARActivityStatusID, result.mstARActivityStatusID)
                                .SetProperty(x => x.UpdatedBy, _user.UserId)
                                .SetProperty(x => x.UpdatedDate, _dtNow)
                            .SetProperty(x => x.IsActive, true)
                            ).ConfigureAwait(false);

                    if (idSONumb.Any())
                    {
                        await uow.Context.Set<trxARSONumberGroup>()
                            .Where(x => idSONumb.Contains(x.ID))
                            .ExecuteUpdateAsync(setters => setters
                                .SetProperty(x => x.mstARActivityStatusID, result.mstARActivityStatusID)
                                .SetProperty(x => x.UpdatedBy, _user.UserId)
                                .SetProperty(x => x.UpdatedDate, _dtNow)
                            ).ConfigureAwait(false);
                    }
                }

                var trxInvoiceTowerDetail = invTowerService.GetListAsIQueryable(uow).AsNoTracking();
                var trxARSONumberGroup = soNumberGroupService.GetListAsIQueryable(uow).AsNoTracking();
                var logARActivity = logARService.GetListAsIQueryable(uow).AsNoTracking();

                var historySources =
                    (
                        from a in trxInvoiceTowerDetail
                        join b in trxARSONumberGroup
                            on a.trxARSONumberGroupID equals b.ID into ab
                        from b in ab.DefaultIfEmpty()
                        join c in logARActivity
                                    on b.SONumber equals c.SONumber into bc
                        from c in bc.DefaultIfEmpty()
                        where a.trxInvoiceID == data.trxInvoiceID
                              && b.ID != null
                              && c.ID != null
                        select new
                        {
                            logARActivityID = c.ID,
                            trxARSONumberGroupID = b.ID,
                            a.trxInvoiceID
                        }
                    ).ToList();

                if (historySources.Any())
                {
                    var historyEntities = historySources.Select(x => new logARActivityHistory
                    {
                        logARActivityID = x.logARActivityID,
                        trxARSONumberGroupID = x.trxARSONumberGroupID,
                        trxInvoiceID = x.trxInvoiceID,
                        Remark = result.Remarks,
                        mstARActivityStatusID = (int)ARStatus.PrintedInvoice
                    }).ToList();

                    await logARHistoryService.AddBulkAsync(uow, historyEntities).ConfigureAwait(false);
                }

                await uow.SaveChangesAsync().ConfigureAwait(false);
                await uow.CommitAsync().ConfigureAwait(false);

                return result;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw;
            }
        }

        private trxTowerSAPReOpen pMappingData(trxTowerSAPDto data)
        {
            return new trxTowerSAPReOpen
            {
                trxInvoiceID = (long)data.trxInvoiceID,
                mstARActivityStatusID = (int)(data.ReturnTo == "process" ? ARStatus.ReturnToARProcess : ARStatus.ReturnToARPayment),
                Remarks = data.Remarks,
            };
        }
    }
}
