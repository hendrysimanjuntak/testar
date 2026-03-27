using ARSystem.Application.DTOs.FIN.PrintInvoice;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.PrintInvoice;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.ARD.PrintInvoice
{
    public class PrintInvoiceSubmitService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IPrintInvoiceSubmitService
    {
        private readonly CurrentUser _user = applicationContext.User;
        private readonly DateTime _dtNow = DateTime.Now;

        #region Print Invoice
        public async Task<trxPrintInvoice> PrintInvoice(trxPrintInvoiceDto data)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                await uow.BeginTransactionAsync().ConfigureAwait(false);

                var printService = serviceProvider.GetRequiredService<ItrxPrintInvoiceService>();
                var invService = serviceProvider.GetRequiredService<ItrxInvoiceService>();
                var invTowerService = serviceProvider.GetRequiredService<ItrxInvoiceTowerService>();
                var soNumberGroupService = serviceProvider.GetRequiredService<ItrxARSONumberGroupService>();
                var logARHistory = serviceProvider.GetRequiredService<IlogARActivityHistoryService>();
                var logAR = serviceProvider.GetRequiredService<IlogARActivityService>();

                var dataList = await printService.GetListAsync(x => data.ID.Contains(x.trxInvoiceID)).ConfigureAwait(false);
                var ids = dataList.Select(x => x.trxInvoiceID).ToList();

                var trxInvoiceTower = await invTowerService.GetListAsync(x => data.ID.Contains((long)x.trxInvoiceID)).ConfigureAwait(false);
                var trxInvoice = await invService.GetListAsync(x => data.ID.Contains(x.ID)).ConfigureAwait(false);
                var idSONumb = trxInvoiceTower.Select(x => x.trxARSONumberGroupID).Distinct().ToList();

                if (ids.Any())
                {
                    if (trxInvoice.FirstOrDefault()?.mstARActivityStatusID == (int)ARStatus.CNInternalFromChecklistInvoice)
                    {
                        await uow.Context.Set<trxInvoice>()
                                .Where(x => ids.Contains(x.ID))
                                .ExecuteUpdateAsync(setters => setters
                                    .SetProperty(x => x.mstARActivityStatusID, (int)ARStatus.PrintedInvoice)
                                    .SetProperty(x => x.UpdatedBy, _user.UserId)
                                    .SetProperty(x => x.UpdatedDate, _dtNow)
                                    .SetProperty(x => x.IsActive, true)
                                ).ConfigureAwait(false);

                        await uow.Context.Set<trxPrintInvoice>()
                            .Where(x => ids.Contains(x.trxInvoiceID))
                            .ExecuteUpdateAsync(setters => setters
                                .SetProperty(x => x.PrintCount, (int?)null)
                                .SetProperty(x => x.UpdatedBy, _user.UserId)
                                .SetProperty(x => x.UpdatedDate, _dtNow)
                                .SetProperty(x => x.IsActive, true)
                            ).ConfigureAwait(false);
                    }
                    else
                    {
                        bool needUpdateInvoice = dataList.FirstOrDefault()?.PrintCount == null;

                        if (needUpdateInvoice)
                        {
                            await uow.Context.Set<trxInvoice>()
                                .Where(x => ids.Contains(x.ID))
                                .ExecuteUpdateAsync(setters => setters
                                    .SetProperty(x => x.mstARActivityStatusID, (int)ARStatus.PrintedInvoice)
                                    .SetProperty(x => x.UpdatedBy, _user.UserId)
                                    .SetProperty(x => x.UpdatedDate, _dtNow)
                                ).ConfigureAwait(false);
                        }

                        await uow.Context.Set<trxPrintInvoice>()
                            .Where(x => ids.Contains(x.trxInvoiceID))
                            .ExecuteUpdateAsync(setters => setters
                                .SetProperty(x => x.PrintCount, x => (x.PrintCount ?? 0) + 1)
                                .SetProperty(x => x.UpdatedBy, _user.UserId)
                                .SetProperty(x => x.UpdatedDate, _dtNow)
                            ).ConfigureAwait(false);
                    }

                    if (idSONumb.Any())
                    {
                        await uow.Context.Set<trxARSONumberGroup>()
                            .Where(x => idSONumb.Contains(x.ID))
                            .ExecuteUpdateAsync(setters => setters
                                .SetProperty(x => x.mstARActivityStatusID, (int)ARStatus.PrintedInvoice)
                                .SetProperty(x => x.UpdatedBy, _user.UserId)
                                .SetProperty(x => x.UpdatedDate, _dtNow)
                            ).ConfigureAwait(false);
                    }
                }

                var trxInvoiceTowerDetail = invTowerService.GetListAsIQueryable(uow).AsNoTracking();
                var trxARSONumberGroup = soNumberGroupService.GetListAsIQueryable(uow).AsNoTracking();
                var logARActivity = logAR.GetListAsIQueryable(uow).AsNoTracking();

                var historySources =
                    (
                        from a in trxInvoiceTowerDetail
                        join b in trxARSONumberGroup
                            on a.trxARSONumberGroupID equals b.ID into ab
                        from b in ab.DefaultIfEmpty()
                        join c in logARActivity
                            on b.SONumber equals c.SONumber into bc
                        from c in bc.DefaultIfEmpty()
                        where ids.Contains((long)a.trxInvoiceID)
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
                        Remark = "Print Invoice",
                        mstARActivityStatusID = (int)ARStatus.PrintedInvoice
                    }).ToList();

                    await logARHistory.AddBulkAsync(uow, historyEntities).ConfigureAwait(false);
                }

                await uow.SaveChangesAsync().ConfigureAwait(false);
                await uow.CommitAsync().ConfigureAwait(false);

                return dataList.FirstOrDefault();
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw;
            }
        }
        #endregion

        #region CN Invoice
        public async Task<List<trxPrintInvoiceCN>> CNInvoice(trxPrintInvoiceDto data)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                await uow.BeginTransactionAsync().ConfigureAwait(false);

                var cnService = serviceProvider.GetRequiredService<ItrxPrintInvoiceCNService>();
                var printService = serviceProvider.GetRequiredService<ItrxPrintInvoiceService>();
                var invHeaderService = serviceProvider.GetRequiredService<ItrxInvoiceService>();
                var invTowerService = serviceProvider.GetRequiredService<ItrxInvoiceTowerService>();
                var soNumberGroupService = serviceProvider.GetRequiredService<ItrxARSONumberGroupService>();
                var logARHistory = serviceProvider.GetRequiredService<IlogARActivityHistoryService>();
                var logAR = serviceProvider.GetRequiredService<IlogARActivityService>();

                var resultCN = pMappingDataCNInvoice(data);
                await cnService.AddBulkAsync(uow, resultCN).ConfigureAwait(false);

                var dataList = await printService.GetListAsync(x => data.ID.Contains(x.trxInvoiceID)).ConfigureAwait(false);
                var ids = dataList.Select(x => x.trxInvoiceID).ToList();

                var trxInvoiceTower = await invTowerService.GetListAsync(x => data.ID.Contains((long)x.trxInvoiceID)).ConfigureAwait(false);
                var idSONumb = trxInvoiceTower.Select(x => x.trxARSONumberGroupID).Distinct().ToList();

                bool CNInternal = data.PICATypeID == 10;
                var status = CNInternal ?
                        (int)ARStatus.CNInternalFromPrintInvoice :
                        (int)ARStatus.CNExternalFromPrintInvoice;
                var isActive = CNInternal;

                if (ids.Any())
                {
                    await uow.Context.Set<trxInvoice>()
                        .Where(x => ids.Contains(x.ID))
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(x => x.mstARActivityStatusID, status)
                            .SetProperty(x => x.UpdatedBy, _user.UserId)
                            .SetProperty(x => x.UpdatedDate, _dtNow)
                            .SetProperty(x => x.IsActive, isActive)
                        ).ConfigureAwait(false);

                    if (idSONumb.Any())
                    {
                        await uow.Context.Set<trxARSONumberGroup>()
                            .Where(x => idSONumb.Contains(x.ID))
                            .ExecuteUpdateAsync(setters => setters
                                .SetProperty(x => x.mstARActivityStatusID, status)
                                .SetProperty(x => x.UpdatedBy, _user.UserId)
                                .SetProperty(x => x.UpdatedDate, _dtNow)
                            ).ConfigureAwait(false);
                    }

                    await uow.Context.Set<trxPrintInvoice>()
                        .Where(x => ids.Contains(x.trxInvoiceID))
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(x => x.UpdatedBy, _user.UserId)
                            .SetProperty(x => x.UpdatedDate, _dtNow)
                            .SetProperty(x => x.IsActive, isActive)
                        ).ConfigureAwait(false);
                }

                var trxInvoiceTowerDetail = invTowerService.GetListAsIQueryable(uow).AsNoTracking();
                var trxARSONumberGroup = soNumberGroupService.GetListAsIQueryable(uow).AsNoTracking();
                var logARActivity = logAR.GetListAsIQueryable(uow).AsNoTracking();

                var historySources =
                    (
                        from a in trxInvoiceTowerDetail
                        join b in trxARSONumberGroup
                            on a.trxARSONumberGroupID equals b.ID into ab
                        from b in ab.DefaultIfEmpty()
                        join c in logARActivity
                            on b.SONumber equals c.SONumber into bc
                        from c in bc.DefaultIfEmpty()
                        where ids.Contains((long)a.trxInvoiceID)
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
                        Remark = "CN from Print Invoice",
                        mstARActivityStatusID = status
                    }).ToList();

                    await logARHistory.AddBulkAsync(uow, historyEntities).ConfigureAwait(false);
                }

                await uow.SaveChangesAsync().ConfigureAwait(false);
                await uow.CommitAsync().ConfigureAwait(false);

                return resultCN;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw;
            }
        }

        private List<trxPrintInvoiceCN> pMappingDataCNInvoice(trxPrintInvoiceDto data)
        {
            return data.ID.Select(id => new trxPrintInvoiceCN
            {
                trxInvoiceID = id,
                PICATypeID = data.PICATypeID,
                PICADetailID = data.PICADetailID
            }).ToList();
        }
        #endregion
    }
}
