using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARD.ChecklistInvoice;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.ChecklistInvoice;
using ARSystem.Infrastructure.Data;
using DocumentFormat.OpenXml.Office2010.Word;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;


namespace ARSystem.Application.Services.Modules.FIN.ARD.ChecklistInvoice
{
    public class ChecklistInvoiceRequestService : IChecklistInvoiceRequestService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly CurrentUser _user;
        private readonly IApplicationContext _applicationContext;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConnectionMultiplexer _redis;
        public ChecklistInvoiceRequestService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceProvider serviceProvider,
            IApplicationContext applicationContext,
            IServiceScopeFactory scopeFactory,
            IConnectionMultiplexer redis)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _serviceProvider = serviceProvider;
            _user = applicationContext.User;
            _applicationContext = applicationContext;
            _scopeFactory = scopeFactory;
            _redis = redis;
        }

        public async Task<bool> SaveCNInvoiceBulky(
            vmChecklistInvoiceRequest post,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message)> progress)
        {
            var currentUser = contextData.User as CurrentUser;
            var currentGroupId = contextData.CompanyGroupID;
            var currentCompanyId = contextData.CompanyID;
            var currentGroupName = contextData.CompanyGroupName;

            using var scope = _scopeFactory.CreateScope();
            var scopedAppContext = scope.ServiceProvider.GetRequiredService<IApplicationContext>();
            scopedAppContext.SetRunContext(
                currentUser,
                currentGroupId,
                currentCompanyId,
                currentGroupName
            );

            var trxInvoiceService =
                scope.ServiceProvider.GetRequiredService<ItrxInvoiceService>();

            var logARActivityHistoryService =
                scope.ServiceProvider.GetRequiredService<IlogARActivityHistoryService>();

            var logARActivityService =
                scope.ServiceProvider.GetRequiredService<IlogARActivityService>();

            var trxARSONumberGroupService =
                scope.ServiceProvider.GetRequiredService<ItrxARSONumberGroupService>();

            var trxInvoiceTowerDetailService =
                scope.ServiceProvider.GetRequiredService<ItrxInvoiceTowerService>();

            var trxCNInvoiceService =
                scope.ServiceProvider.GetRequiredService<ItrxCNInvoiceService>();

            using var uowAR =
                _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

            int total = post?.Invoices?.Count ?? 0;
            int processed = 0;


            if (total == 0)
            {
                progress?.Report((100, "No invoice to process"));
                return true;
            }

            progress?.Report((0, "Starting CN Invoice process..."));

            await uowAR.BeginTransactionAsync();

            try
            {
                foreach (var invoice in post.Invoices)
                {
                    var trxInvoice =
                        await trxInvoiceService.GetByPKAsync(invoice.InvoiceId);

                    if (invoice == null)
                    {
                        processed++;
                        continue;
                    }

                    int nextStatusId = post.CNTypeID == 10 ? 28 : 29;
                    trxInvoice.mstARActivityStatusID = nextStatusId;
                    trxInvoice.UpdatedBy = _user.UserId;
                    trxInvoice.UpdatedDate = DateTime.UtcNow;

                    if (nextStatusId == 29)
                    {
                        trxInvoice.IsActive = false;

                        var towerDetails = await trxInvoiceTowerDetailService
                            .GetListAsIQueryable(uowAR)
                            .Where(x => x.trxInvoiceID == invoice.InvoiceId && x.IsActive == true)
                            .ToListAsync();

                        foreach (var detail in towerDetails)
                        {
                            detail.IsActive = false;
                            detail.UpdatedBy = currentUser.UserId;
                            detail.UpdatedDate = DateTime.UtcNow;
                        }

                        await trxInvoiceTowerDetailService.UpdateBulkAsync(uowAR, towerDetails);
                    }

                    await trxInvoiceService.UpdateAsync(trxInvoice);


                    var trxCNInvoice = new trxCNInvoice
                    {
                        trxInvoiceID = invoice.InvoiceId,
                        mstPICATypeID = post.CNTypeID,
                        mstPICADetailID = post.CNDetailID,
                    };

                    await trxCNInvoiceService.AddAsync(uowAR, trxCNInvoice);

                    var trxARSONumberGroup = trxARSONumberGroupService
                        .GetListAsIQueryable(uowAR)
                        .AsNoTracking();

                    var trxInvoiceTowerDetail = trxInvoiceTowerDetailService
                        .GetListAsIQueryable(uowAR)
                        .AsNoTracking();

                    var logARActivity = logARActivityService
                        .GetListAsIQueryable(uowAR)
                        .AsNoTracking();

                    var historySources =
                    (
                        from a in trxInvoiceTowerDetailService
                            .GetListAsIQueryable(uowAR)
                            .AsNoTracking()

                        join b in trxARSONumberGroupService
                            .GetListAsIQueryable(uowAR)
                            on a.trxARSONumberGroupID equals b.ID

                        join c in logARActivityService
                            .GetListAsIQueryable(uowAR)
                            on b.SONumber equals c.SONumber

                        where a.trxInvoiceID == invoice.InvoiceId
                        select new
                        {
                            LogARActivityID = c.ID,
                            TrxARSONumberGroup = b
                        }
                    ).ToList();

                    foreach (var item in historySources)
                    {
                        item.TrxARSONumberGroup.mstARActivityStatusID = nextStatusId;
                        item.TrxARSONumberGroup.UpdatedBy = currentUser.UserId;
                        item.TrxARSONumberGroup.UpdatedDate = DateTime.Now;

                        await trxARSONumberGroupService.UpdateAsync(item.TrxARSONumberGroup);
                    }

                    if (historySources.Any())
                    {
                        var historyEntities = historySources.Select(x => new logARActivityHistory
                        {
                            logARActivityID = x.LogARActivityID,
                            trxARSONumberGroupID = x.TrxARSONumberGroup.ID,
                            trxInvoiceID = invoice.InvoiceId,
                            Remark = "CN Invoice Bulky",
                            mstARActivityStatusID = nextStatusId,
                            CreatedDate = DateTime.UtcNow,
                            CreatedBy = currentUser.UserId,
                            IsActive = true
                        }).ToList();


                        await logARActivityHistoryService.AddBulkAsync(uowAR, historyEntities);
                    }

                    processed++;

                    int percent = (processed * 100) / total;

                    progress?.Report((
                        percent,
                        $"Processing Invoice {processed}/{total} : {invoice.InvoiceNumber}"
                    ));
                }

                await uowAR.SaveChangesAsync();
                await uowAR.CommitAsync();

                progress?.Report((100, "CN Invoice process completed"));

                return true;
            }
            catch(Exception ex)
            {
                await uowAR.RollbackAsync();
                progress?.Report((-1, $"ERROR While Processing Data!"));
                throw;
            }
        }

        public async Task<bool> SaveCNInvoiceSingle(vmChecklistInvoiceRequest post)
        {
            var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
            await uowAR.BeginTransactionAsync();

            try
            {
                var trxInvoiceService =
                    _serviceProvider.GetRequiredService<ItrxInvoiceService>();

                var logARActivityHistoryService = _serviceProvider.GetRequiredService<IlogARActivityHistoryService>();

                var logARActivityService = _serviceProvider.GetRequiredService<IlogARActivityService>();

                var trxARSONumberGroupService = _serviceProvider.GetRequiredService<ItrxARSONumberGroupService>();

                var trxInvoiceTowerDetailService = _serviceProvider.GetRequiredService<ItrxInvoiceTowerService>();

                var trxCNInvoiceService = _serviceProvider.GetRequiredService<ItrxCNInvoiceService>();

                var data = post.Invoices?.FirstOrDefault();

                var invoice =
                    await trxInvoiceService.GetByPKAsync(data.InvoiceId);

                int nextStatusId = post.CNTypeID == 10 ? 28 : 29;

                invoice.mstARActivityStatusID = nextStatusId;
                invoice.UpdatedBy = _user.UserId;
                invoice.UpdatedDate = DateTime.UtcNow;

                if (nextStatusId == 29)
                {
                    invoice.IsActive = false;

                    var towerDetails = await trxInvoiceTowerDetailService
                        .GetListAsIQueryable(uowAR)
                        .Where(x => x.trxInvoiceID == invoice.ID && x.IsActive == true)
                        .ToListAsync();

                    foreach (var detail in towerDetails)
                    {
                        detail.IsActive = false;
                        detail.UpdatedBy = _user.UserId;
                        detail.UpdatedDate = DateTime.UtcNow;
                    }

                    await trxInvoiceTowerDetailService.UpdateBulkAsync(uowAR, towerDetails);
                }

                await trxInvoiceService.UpdateAsync(invoice);

                var trxCNInvoice = new trxCNInvoice
                {
                    trxInvoiceID = data.InvoiceId,
                    mstPICATypeID = post.CNTypeID,
                    mstPICADetailID = post.CNDetailID,
                };

                await trxCNInvoiceService.AddAsync(uowAR, trxCNInvoice);

                var trxARSONumberGroup = trxARSONumberGroupService
                .GetListAsIQueryable(uowAR)
                .AsNoTracking();

                var trxInvoiceTowerDetail = trxInvoiceTowerDetailService
                    .GetListAsIQueryable(uowAR)
                    .AsNoTracking();

                var logARActivity = logARActivityService
                    .GetListAsIQueryable(uowAR)
                    .AsNoTracking();

                var historySources =
                     (
                         from a in trxInvoiceTowerDetailService
                             .GetListAsIQueryable(uowAR)
                             .AsNoTracking()

                         join b in trxARSONumberGroupService
                             .GetListAsIQueryable(uowAR)
                             on a.trxARSONumberGroupID equals b.ID

                         join c in logARActivityService
                             .GetListAsIQueryable(uowAR)
                             on b.SONumber equals c.SONumber

                         where a.trxInvoiceID == invoice.ID
                         select new
                         {
                             LogARActivityID = c.ID,
                             TrxARSONumberGroup = b
                         }
                     ).ToList();

                foreach (var item in historySources)
                {
                    item.TrxARSONumberGroup.mstARActivityStatusID = nextStatusId;
                    item.TrxARSONumberGroup.UpdatedBy = _user.UserId;
                    item.TrxARSONumberGroup.UpdatedDate = DateTime.Now;

                    await trxARSONumberGroupService.UpdateAsync(item.TrxARSONumberGroup);
                }

                if (historySources.Any())
                {
                    var historyEntities = historySources.Select(x => new logARActivityHistory
                    {
                        logARActivityID = x.LogARActivityID,
                        trxARSONumberGroupID = x.TrxARSONumberGroup.ID,
                        trxInvoiceID = invoice.ID,
                        Remark = "CN Invoice",
                        mstARActivityStatusID = nextStatusId,
                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = _user.UserId,
                        IsActive = true
                    }).ToList();


                    await logARActivityHistoryService.AddBulkAsync(uowAR, historyEntities);
                }

                await uowAR.SaveChangesAsync();
                await uowAR.CommitAsync();

                return true;
            }
            catch(Exception ex)
            {
                await uowAR.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> ApproveInvoiceBulky(
            vmChecklistInvoiceRequest post,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message)> progress)
        {
            var currentUser = contextData.User as CurrentUser;
            var currentGroupId = contextData.CompanyGroupID;
            var currentCompanyId = contextData.CompanyID;
            var currentGroupName = contextData.CompanyGroupName;

            using var scope = _scopeFactory.CreateScope();
            var scopedAppContext = scope.ServiceProvider.GetRequiredService<IApplicationContext>();
            scopedAppContext.SetRunContext(
                currentUser,
                currentGroupId,
                currentCompanyId,
                currentGroupName
            );

            var trxInvoiceService =
                scope.ServiceProvider.GetRequiredService<ItrxInvoiceService>();

            var logARActivityHistoryService =
                scope.ServiceProvider.GetRequiredService<IlogARActivityHistoryService>();

            var logARActivityService =
                scope.ServiceProvider.GetRequiredService<IlogARActivityService>();

            var trxARSONumberGroupService =
                scope.ServiceProvider.GetRequiredService<ItrxARSONumberGroupService>();

            var trxInvoiceTowerDetailService =
                scope.ServiceProvider.GetRequiredService<ItrxInvoiceTowerService>();

            var mstDocumentInvoiceService =
                scope.ServiceProvider.GetRequiredService<ImstDocumentInvoiceService>();

            var trxInvoiceDocumentDetailService =
                scope.ServiceProvider.GetRequiredService<ItrxInvoiceDocumentChecklistService>();

            using var uowAR =
                _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

            int total = post?.Invoices?.Count ?? 0;
            int processed = 0;


            var mstDocumentInvoiceIds = await mstDocumentInvoiceService.GetListAsIQueryable(uowAR).AsNoTracking()
                .Where(x => x.CustomerID == post.customerInvoiceID && x.IsActive == true)
                .Select(x => x.ID).ToListAsync();

            if (total == 0)
            {
                progress?.Report((100, "No invoice to process"));
                return true;
            }

            progress?.Report((0, "Starting Approve Bulky Invoice process..."));

            await uowAR.BeginTransactionAsync();

            try
            {
                foreach (var invoice in post.Invoices)
                {
                    var trxInvoice =
                        await trxInvoiceService.GetByPKAsync(invoice.InvoiceId);

                    if (invoice == null)
                    {
                        processed++;
                        continue;
                    }

                    trxInvoice.mstARActivityStatusID = 10;
                    trxInvoice.ChecklistDateARData = DateTime.Now;
                    trxInvoice.UpdatedBy = currentUser.UserId;
                    trxInvoice.UpdatedDate = DateTime.UtcNow;

                    await trxInvoiceService.UpdateAsync(trxInvoice);

                    var documentEntities = mstDocumentInvoiceIds.Select(docId => new trxInvoiceDocumentChecklist
                    {
                        trxInvoiceID = invoice.InvoiceId,
                        mstDocumentInvoiceID = docId,
                        //ChecklistDateARData = DateTime.Now,
                        IsCheckedARData = true
                    });

                    await trxInvoiceDocumentDetailService.AddBulkAsync(uowAR, documentEntities);
                    await uowAR.SaveChangesAsync();

                    var trxARSONumberGroup = trxARSONumberGroupService
                        .GetListAsIQueryable(uowAR)
                        .AsNoTracking();

                    var trxInvoiceTowerDetail = trxInvoiceTowerDetailService
                        .GetListAsIQueryable(uowAR)
                        .AsNoTracking();

                    var logARActivity = logARActivityService
                        .GetListAsIQueryable(uowAR)
                        .AsNoTracking();

                    var historySources =
                    (
                        from a in trxInvoiceTowerDetailService
                            .GetListAsIQueryable(uowAR)
                            .AsNoTracking()

                        join b in trxARSONumberGroupService
                            .GetListAsIQueryable(uowAR)
                            on a.trxARSONumberGroupID equals b.ID

                        join c in logARActivityService
                            .GetListAsIQueryable(uowAR)
                            on b.SONumber equals c.SONumber

                        where a.trxInvoiceID == invoice.InvoiceId
                        select new
                        {
                            LogARActivityID = c.ID,
                            TrxARSONumberGroup = b
                        }
                    ).ToList();

                    foreach (var item in historySources)
                    {
                        item.TrxARSONumberGroup.mstARActivityStatusID = 10;
                        item.TrxARSONumberGroup.UpdatedBy = currentUser.UserId;
                        item.TrxARSONumberGroup.UpdatedDate = DateTime.Now;

                        await trxARSONumberGroupService.UpdateAsync(item.TrxARSONumberGroup);
                    }

                    if (historySources.Any())
                    {
                        var historyEntities = historySources.Select(x => new logARActivityHistory
                        {
                            logARActivityID = x.LogARActivityID,
                            trxARSONumberGroupID = x.TrxARSONumberGroup.ID,
                            trxInvoiceID = invoice.InvoiceId,
                            Remark = "Approve Invoice Bulky",
                            mstARActivityStatusID = 10,
                            CreatedDate = DateTime.UtcNow,
                            CreatedBy = currentUser.UserId,
                            IsActive = true
                        }).ToList();


                        await logARActivityHistoryService.AddBulkAsync(uowAR, historyEntities);
                    }

                    processed++;

                    int percent = (processed * 100) / total;

                    progress?.Report((
                        percent,
                        $"Processing Invoice {processed}/{total} : {invoice.InvoiceNumber}"
                    ));
                }

                await uowAR.SaveChangesAsync();
                await uowAR.CommitAsync();

                progress?.Report((100, "Approve Invoice process completed"));

                return true;
            }
            catch(Exception ex)
            {
                await uowAR.RollbackAsync();

                progress?.Report((-1, $"ERROR While Processing Data!"));

                throw;
            }
        }

        public async Task<bool> Submit(vmChecklistInvoiceSubmit post)
        {
            var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
            await uowAR.BeginTransactionAsync();

            try
                {
                var trxInvoiceService =
                        _serviceProvider.GetRequiredService<ItrxInvoiceService>();

                var logARActivityHistoryService = _serviceProvider.GetRequiredService<IlogARActivityHistoryService>();

                var logARActivityService = _serviceProvider.GetRequiredService<IlogARActivityService>();

                var trxARSONumberGroupService = _serviceProvider.GetRequiredService<ItrxARSONumberGroupService>();

                var trxInvoiceTowerDetailService = _serviceProvider.GetRequiredService<ItrxInvoiceTowerService>();

                var trxInvoiceDocumentDetailService = _serviceProvider.GetRequiredService<ItrxInvoiceDocumentChecklistService>();

                var invoice =
                    await trxInvoiceService.GetByPKAsync(post.InvoiceId);

                invoice.mstARActivityStatusID = 10;
                invoice.ChecklistDateARData = DateTime.Now;
                invoice.UpdatedBy = _user.UserId;
                invoice.UpdatedDate = DateTime.UtcNow;

                await trxInvoiceService.UpdateAsync(invoice);

                var trxARSONumberGroup = trxARSONumberGroupService
                    .GetListAsIQueryable(uowAR)
                    .AsNoTracking();

                var trxInvoiceTowerDetail = trxInvoiceTowerDetailService 
                    .GetListAsIQueryable(uowAR)
                    .AsNoTracking();

                var logARActivity = logARActivityService
                    .GetListAsIQueryable(uowAR)
                    .AsNoTracking();

                var historySources =
                      (
                          from a in trxInvoiceTowerDetailService
                              .GetListAsIQueryable(uowAR)
                              .AsNoTracking()

                          join b in trxARSONumberGroupService
                              .GetListAsIQueryable(uowAR)
                              on a.trxARSONumberGroupID equals b.ID

                          join c in logARActivityService
                              .GetListAsIQueryable(uowAR)
                              on b.SONumber equals c.SONumber

                          where a.trxInvoiceID == invoice.ID
                          select new
                          {
                              LogARActivityID = c.ID,
                              TrxARSONumberGroup = b
                          }
                      ).ToList();

                foreach (var item in historySources)
                {
                    item.TrxARSONumberGroup.mstARActivityStatusID = 10;
                    item.TrxARSONumberGroup.UpdatedBy = _user.UserId;
                    item.TrxARSONumberGroup.UpdatedDate = DateTime.Now;

                    await trxARSONumberGroupService.UpdateAsync(item.TrxARSONumberGroup);
                }

                if (historySources.Any())
                {
                    var historyEntities = historySources.Select(x => new logARActivityHistory
                    {
                        logARActivityID = x.LogARActivityID,
                        trxARSONumberGroupID = x.TrxARSONumberGroup.ID,
                        trxInvoiceID = invoice.ID,
                        Remark = "Submit Checklist Document",
                        mstARActivityStatusID = 10,
                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = _user.UserId,
                        IsActive = true
                    }).ToList();


                    await logARActivityHistoryService.AddBulkAsync(uowAR, historyEntities);
                }

                if (post.DocumentIDs != null)
                {
                    var documentDetails = post.DocumentIDs
                    .Select(docId => new trxInvoiceDocumentChecklist
                    {
                        trxInvoiceID = post.InvoiceId,
                        mstDocumentInvoiceID = docId,
                        //ChecklistDateARData = DateTime.Now,
                        IsCheckedARData = true
                    })
                    .ToList();
                    await trxInvoiceDocumentDetailService.AddBulkAsync(uowAR, documentDetails);
                }

                await uowAR.SaveChangesAsync();
                await uowAR.CommitAsync();

                return true;
            }
            catch(Exception ex)
            {
                await uowAR.RollbackAsync();
                throw;
            }
        }

    }
    public class LogARActivitySourceDto
    {
        public long LogARActivityID { get; set; }
        public long TrxARSONumberGroupID { get; set; }
    }

}
