using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.SubmitOperator;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.ChecklistInvoice;
using ARSystem.Domain.Models.ViewModels.FIN.SubmitOperator;
using ARSystem.Infrastructure.Data;
using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARR.SubmitOperator
{
    public class SubmitOperatorRequestService : ISubmitOperatorRequestService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly CurrentUser _user;
        private readonly IApplicationContext _applicationContext;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConnectionMultiplexer _redis;

        public SubmitOperatorRequestService(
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

        public async Task<bool> SubmitInvoiceBulky(
            vmSubmitOperatorRequest post,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message)> progress)
        {
            if (post?.Invoices == null || !post.Invoices.Any())
            {
                progress?.Report((100, "No invoice to process"));
                return true;
            }

            var currentUser = contextData.User as CurrentUser
                ?? throw new InvalidOperationException("Invalid user context");

            using var scope = _scopeFactory.CreateScope();

            var scopedAppContext = scope.ServiceProvider.GetRequiredService<IApplicationContext>();
            scopedAppContext.SetRunContext(
                currentUser,
                contextData.CompanyGroupID,
                contextData.CompanyID,
                contextData.CompanyGroupName
            );

            var trxInvoiceService =
                scope.ServiceProvider.GetRequiredService<ItrxInvoiceService>();
            var trxInvoiceDocumentDetailService =
                scope.ServiceProvider.GetRequiredService<ItrxInvoiceDocumentChecklistService>();
            var trxInvoiceTowerDetailService =
                scope.ServiceProvider.GetRequiredService<ItrxInvoiceTowerService>();
            var trxARSONumberGroupService =
                scope.ServiceProvider.GetRequiredService<ItrxARSONumberGroupService>();
            var logARActivityService =
                scope.ServiceProvider.GetRequiredService<IlogARActivityService>();
            var logARActivityHistoryService =
                scope.ServiceProvider.GetRequiredService<IlogARActivityHistoryService>();
            var trxSubmitOperatorService =
                scope.ServiceProvider.GetRequiredService<ItrxSubmitOperatorService>();

            using var uowAR =
                _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

            int total = post.Invoices.Count;
            int processed = 0;
            //const int nextStatusID = 12; // Received by AR Collection

            int nextStatusID = post.Status switch
            {
                1 => 12,
                0 => 13,
                2 => 11,
                _ => throw new ArgumentException("Invalid status")
            };

            progress?.Report((0, "Starting Submit Invoice Bulky process..."));

            await uowAR.BeginTransactionAsync();

            try
            {
                var trxInvoiceTowerDetails = trxInvoiceTowerDetailService
                    .GetListAsIQueryable(uowAR)
                    .AsNoTracking();

                var trxARSONumberGroups = trxARSONumberGroupService
                    .GetListAsIQueryable(uowAR)
                    .AsNoTracking();

                var logARActivities = logARActivityService
                    .GetListAsIQueryable(uowAR)
                    .AsNoTracking();

                foreach (var invoice in post.Invoices)
                {
                    var trxInvoice = await trxInvoiceService.GetByPKAsync(invoice.InvoiceId);
                    if (trxInvoice == null)
                    {
                        processed++;
                        continue;
                    }

                    trxInvoice.mstARActivityStatusID = nextStatusID;
                    trxInvoice.ChecklistDateARCollection = DateTime.Now;
                    trxInvoice.UpdatedBy = currentUser.UserId;
                    trxInvoice.UpdatedDate = DateTime.UtcNow;

                    await trxInvoiceService.UpdateAsync(trxInvoice);

                    var documents = await trxInvoiceDocumentDetailService
                        .GetListAsIQueryable(uowAR)
                        .Where(x => x.trxInvoiceID == invoice.InvoiceId)
                        .ToListAsync();

                    if (documents.Any())
                    {
                        foreach (var doc in documents)
                        {
                            doc.IsReceivedARCollection = true;
                            doc.UpdatedBy = currentUser.UserId;
                            doc.UpdatedDate = DateTime.UtcNow;
                        }

                        await trxInvoiceDocumentDetailService
                            .UpdateBulkAsync(uowAR, documents);
                    }

                    var trxSubmitOperator = new trxSubmitOperator()
                    {
                        trxInvoiceID = invoice.InvoiceId.Value,
                        mstSubmitOperatorStatusID = post.Status,
                        Remarks = post.Remarks,
                    };

                    await trxSubmitOperatorService.AddAsync(uowAR, trxSubmitOperator);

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
                        item.TrxARSONumberGroup.mstARActivityStatusID = nextStatusID;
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
                            Remark = post.Remarks,
                            mstARActivityStatusID = nextStatusID,
                            CreatedDate = DateTime.UtcNow,
                            CreatedBy = currentUser.UserId,
                            IsActive = true
                        }).ToList();


                        await logARActivityHistoryService.AddBulkAsync(uowAR, historyEntities);
                    }

                    processed++;
                    progress?.Report((
                        processed * 100 / total,
                        $"Processing Invoice {processed}/{total} : {invoice.InvoiceNumber}"
                    ));
                }

                await uowAR.CommitAsync();

                progress?.Report((100, "Submit Operator Bulky completed successfully"));
                return true;
            }
            catch (Exception ex)
            {
                await uowAR.RollbackAsync();
                progress?.Report((-1, $"ERROR: {ex.Message}"));
                throw;
            }
        }

        public async Task<bool> SubmitSingle(vmSubmitOperatorRequestSingle post)
        {
            using var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
            await uowAR.BeginTransactionAsync();

            try
            {
                var trxInvoiceService = _serviceProvider.GetRequiredService<ItrxInvoiceService>();
                var trxInvoiceDocumentDetailService = _serviceProvider.GetRequiredService<ItrxInvoiceDocumentChecklistService>();
                var trxSubmitOperatorService = _serviceProvider.GetRequiredService<ItrxSubmitOperatorService>();
                var logARActivityHistoryService = _serviceProvider.GetRequiredService<IlogARActivityHistoryService>();
                var logARActivityService = _serviceProvider.GetRequiredService<IlogARActivityService>();
                var trxARSONumberGroupService = _serviceProvider.GetRequiredService<ItrxARSONumberGroupService>();
                var trxInvoiceTowerDetailService = _serviceProvider.GetRequiredService<ItrxInvoiceTowerService>();


                int nextActivityStatusID = post.Status switch
                {
                    1 => 12, //approve
                    0 => 13, //reject
                    2 => 11, //gr/sap
                    _ => throw new ArgumentException("Invalid status")
                };

                var invoice = await trxInvoiceService.GetByPKAsync(post.trxInvoiceID);
                if (invoice == null)
                    throw new Exception("Invoice not found");

                invoice.mstARActivityStatusID = nextActivityStatusID;
                invoice.UpdatedBy = _user.UserId;
                invoice.UpdatedDate = DateTime.Now;
                invoice.ChecklistDateARCollection = DateTime.Now;

                await trxInvoiceService.UpdateAsync(invoice);

                var documents = await trxInvoiceDocumentDetailService
                    .GetListAsIQueryable(uowAR)
                    .Where(x =>
                        x.trxInvoiceID == post.trxInvoiceID &&
                        x.mstDocumentInvoiceID.HasValue)
                    .ToListAsync();

                var payloadMap = post.Documents
                    .GroupBy(x => x.mstDocumentInvoiceID)
                    .ToDictionary(g => g.Key, g => g.First());

                foreach (var doc in documents)
                {
                    if (!payloadMap.TryGetValue(doc.mstDocumentInvoiceID!.Value, out var payload))
                        continue;

                    doc.IsReceivedARCollection = payload.IsReceivedARCollection;
                    doc.RemarkARCollection = payload.RemarkARCollection;
                    doc.UpdatedBy = _user.UserId;
                    doc.UpdatedDate = DateTime.UtcNow;
                }

                await trxInvoiceDocumentDetailService.UpdateBulkAsync(documents);

                var trxSubmitOperator = new trxSubmitOperator
                {
                    trxInvoiceID = post.trxInvoiceID,
                    mstSubmitOperatorStatusID = post.Status,
                    Remarks = "Submit Operator",
                    CreatedBy = _user.UserId,
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                };

                await trxSubmitOperatorService.AddAsync(uowAR, trxSubmitOperator);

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
                    item.TrxARSONumberGroup.mstARActivityStatusID = nextActivityStatusID;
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
                        Remark = "Submit Operator",
                        mstARActivityStatusID = nextActivityStatusID,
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


    }
}
