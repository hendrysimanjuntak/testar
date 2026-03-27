using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ARPayment;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.ARPayment;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARR.ARPayment
{
    public class ARPaymentRequestBulkyService : IARPaymentRequestBulkyService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly CurrentUser _user;

        public ARPaymentRequestBulkyService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceScopeFactory scopeFactory,
            IApplicationContext applicationContext)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _scopeFactory = scopeFactory;
            _user = applicationContext.User;
        }

        public async Task SubmitBulky(
            vmARPaymentRequestBulky post,
            IProgress<(int percent, string message)> progress,
            BackgroundRunContext contextData)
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

            var trxInvoiceService = scope.ServiceProvider.GetRequiredService<ItrxInvoiceService>();
            var logARActivityHistoryService = scope.ServiceProvider.GetRequiredService<IlogARActivityHistoryService>();
            var logARActivityService = scope.ServiceProvider.GetRequiredService<IlogARActivityService>();
            var trxARSONumberGroupService = scope.ServiceProvider.GetRequiredService<ItrxARSONumberGroupService>();
            var trxInvoiceTowerDetailService = scope.ServiceProvider.GetRequiredService<ItrxInvoiceTowerService>();
            var trxInvoicePaymentService = scope.ServiceProvider.GetRequiredService<ItrxInvoicePaymentService>();

            using var uowAR =
                _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

            int total = post.Records.Count;
            int processed = 0;

            progress?.Report((0, "Starting AR Payment Bulky process..."));

            await uowAR.BeginTransactionAsync();

            try
            {
                // ===============================
                // 1️⃣ PRELOAD DATA (NO N+1)
                // ===============================

                var invoiceIds = post.Records
                    .Select(x => x.InvoiceID)
                    .Distinct()
                    .ToList();

                var invoices = await trxInvoiceService
                    .GetListAsIQueryable(uowAR)
                    .Where(x => invoiceIds.Contains(x.ID))
                    .ToDictionaryAsync(x => x.ID);

                var towerDetails = await trxInvoiceTowerDetailService
                    .GetListAsIQueryable(uowAR)
                    .Where(x => x.trxInvoiceID.HasValue &&
                                invoiceIds.Contains(x.trxInvoiceID.Value))
                    .ToListAsync();


                var arsoIds = towerDetails
                    .Select(x => x.trxARSONumberGroupID)
                    .Distinct()
                    .ToList();

                var arsoGroups = await trxARSONumberGroupService
                    .GetListAsIQueryable(uowAR)
                    .Where(x => arsoIds.Contains(x.ID))
                    .ToDictionaryAsync(x => x.ID);

                var soNumbers = arsoGroups.Values
                    .Select(x => x.SONumber)
                    .Distinct()
                    .ToList();

                var logActivities = await logARActivityService
                    .GetListAsIQueryable(uowAR)
                    .Where(x => soNumbers.Contains(x.SONumber))
                    .ToListAsync();

                var logActivityDict = logActivities
                    .GroupBy(x => x.SONumber)
                    .ToDictionary(g => g.Key, g => g.First());

                var invoicePayments = new List<trxInvoicePayment>();
                var historyEntities = new List<logARActivityHistory>();

                // ===============================
                // 2️⃣ PROCESS IN MEMORY
                // ===============================

                foreach (var record in post.Records)
                {
                    if (!invoices.TryGetValue(record.InvoiceID, out var invoice))
                        continue;

                    int nextStatusID = record.PaidStatus switch
                    {
                        "PARTIAL" => 30,
                        "FULL" => 31,
                        "OVERPAID" => 32,
                        _ => 0
                    };

                    int paymentTypeID = record.PaidStatus switch
                    {
                        "PARTIAL" => 1,
                        "FULL" => 2,
                        "OVERPAID" => 3,
                        _ => 0
                    };

                    invoice.mstARActivityStatusID = nextStatusID;
                    invoice.mstPaymentTypeID = paymentTypeID;
                    invoice.UpdatedBy = currentUser.UserId;
                    invoice.UpdatedDate = DateTime.UtcNow;

                    await trxInvoiceService.UpdateAsync(uowAR, invoice);

                    invoicePayments.Add(new trxInvoicePayment
                    {
                        trxInvoiceID = record.InvoiceID,
                        PaidAmount = record.PaidAmount,
                        WAPU = record.WAPU,
                        RTGS = record.RTGS,
                        Penalty = record.Penalty,
                        Rounding = record.Rounding,
                        PaidDate = record.PaidDate,
                        DocumentPayment = record.DocumentPayment
                    });

                    var relatedTowers = towerDetails
                        .Where(x => x.trxInvoiceID == invoice.ID);

                    foreach (var tower in relatedTowers)
                    {
                        if (!tower.trxARSONumberGroupID.HasValue ||
                            !arsoGroups.TryGetValue(tower.trxARSONumberGroupID.Value, out var arso))
                        continue;

                        arso.mstARActivityStatusID = nextStatusID;
                        arso.UpdatedBy = currentUser.UserId;
                        arso.UpdatedDate = DateTime.UtcNow;

                        if (logActivityDict.TryGetValue(arso.SONumber, out var log))
                        {
                            historyEntities.Add(new logARActivityHistory
                            {
                                logARActivityID = log.ID,
                                trxARSONumberGroupID = arso.ID,
                                trxInvoiceID = invoice.ID,
                                Remark = "CN Invoice",
                                mstARActivityStatusID = nextStatusID,
                                IsActive = true,
                                CreatedBy = currentUser.UserId,
                                CreatedDate = DateTime.UtcNow
                            });
                        }
                    }

                    processed++;
                    int percent = (processed * 100) / total;

                    progress?.Report((
                        percent,
                        $"Processing Invoice {processed}/{total} : {invoice.InvoiceNumber}"
                    ));
                }

                // ===============================
                // 3️⃣ BULK INSERT + SAVE ONCE
                // ===============================

                if (invoicePayments.Any())
                    await trxInvoicePaymentService.AddBulkAsync(uowAR, invoicePayments);

                if (historyEntities.Any())
                    await logARActivityHistoryService.AddBulkAsync(uowAR, historyEntities);

                await uowAR.SaveChangesAsync();
                await uowAR.CommitAsync();

                progress?.Report((100, "AR Payment Bulky process completed"));
            }
            catch
            {
                await uowAR.RollbackAsync();
                progress?.Report((-1, "ERROR While Processing Data!"));
                throw;
            }
        }


        //public async Task SubmitBulky(vmARPaymentRequestBulky post, IProgress<(int percent, string message)> progress, BackgroundRunContext contextData)
        //{
        //    var currentUser = contextData.User as CurrentUser;
        //    var currentGroupId = contextData.CompanyGroupID;
        //    var currentCompanyId = contextData.CompanyID;
        //    var currentGroupName = contextData.CompanyGroupName;

        //    using var scope = _scopeFactory.CreateScope();
        //    var scopedAppContext = scope.ServiceProvider.GetRequiredService<IApplicationContext>();
        //    scopedAppContext.SetRunContext(
        //        currentUser,
        //        currentGroupId,
        //        currentCompanyId,
        //        currentGroupName
        //    );

        //    var trxInvoiceService = scope.ServiceProvider.GetRequiredService<ItrxInvoiceService>();

        //    var logARActivityHistoryService = scope.ServiceProvider.GetRequiredService<IlogARActivityHistoryService>();

        //    var logARActivityService = scope.ServiceProvider.GetRequiredService<IlogARActivityService>();

        //    var trxARSONumberGroupService = scope.ServiceProvider.GetRequiredService<ItrxARSONumberGroupService>();

        //    var trxInvoiceTowerDetailService = scope.ServiceProvider.GetRequiredService<ItrxInvoiceTowerService>();

        //    var trxInvoicePaymentService = scope.ServiceProvider.GetRequiredService<ItrxInvoicePaymentService>();

        //    using var uowAR =
        //        _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

        //    int total = post.Records.Count;
        //    int processed = 0;

        //    progress?.Report((0, "Starting AR Payment Bulky process..."));

        //    int batchSize = 50;
        //    int batchCounter = 0;

        //    await uowAR.BeginTransactionAsync();

        //    try
        //    {
        //        var trxARSONumberGroup = trxARSONumberGroupService
        //            .GetListAsIQueryable(uowAR)
        //            .AsNoTracking();

        //        var trxInvoiceTowerDetail = trxInvoiceTowerDetailService
        //            .GetListAsIQueryable(uowAR)
        //            .AsNoTracking();

        //        var logARActivity = logARActivityService
        //            .GetListAsIQueryable(uowAR)
        //            .AsNoTracking();

        //        foreach (var record in post.Records)
        //        {
        //            int nextStatusID = record.PaymentType == "PARTIAL" ? 30
        //               : record.PaymentType == "FULL" ? 31
        //               : record.PaymentType == "OVERPAID" ? 32
        //               : 0;

        //            int PaymentTypeID = record.PaymentType == "PARTIAL" ? 1
        //               : record.PaymentType == "FULL" ? 2
        //               : record.PaymentType == "OVERPAID" ? 3
        //               : 0;

        //            var invoice = await trxInvoiceService.GetByPKAsync(record.InvoiceID);

        //            invoice.mstARActivityStatusID = nextStatusID;
        //            invoice.mstPaymentTypeID = PaymentTypeID;
        //            invoice.UpdatedBy = currentUser.UserId;
        //            invoice.UpdatedDate = DateTime.UtcNow;

        //            await trxInvoiceService.UpdateAsync(uowAR, invoice);

        //            var trxInvoicePaymentDt = new trxInvoicePayment
        //            {
        //                trxInvoiceID = record.InvoiceID,
        //                PaidAmount = record.PaidAmount,
        //                WAPU = record.WAPU,
        //                RTGS = record.RTGS,
        //                Penalty = record.Penalty,
        //                Rounding = record.Rounding,
        //                PaidDate = record.PaidDate,
        //                DocumentPayment = record.DocumentPayment
        //            };

        //            await trxInvoicePaymentService.AddAsync(uowAR, trxInvoicePaymentDt);

        //            var historySources =
        //            (
        //                from a in trxInvoiceTowerDetail
        //                join b in trxARSONumberGroup
        //                    on a.trxARSONumberGroupID equals b.ID
        //                join c in logARActivity
        //                    on b.SONumber equals c.SONumber
        //                where a.trxInvoiceID == invoice.ID
        //                select new
        //                {
        //                    LogARActivityID = c.ID,
        //                    TrxARSONumberGroup = b
        //                }
        //            ).ToList();

        //            foreach (var item in historySources)
        //            {
        //                item.TrxARSONumberGroup.mstARActivityStatusID = nextStatusID;
        //                item.TrxARSONumberGroup.UpdatedBy = currentUser.UserId;
        //                item.TrxARSONumberGroup.UpdatedDate = DateTime.UtcNow;

        //                await trxARSONumberGroupService.UpdateAsync(item.TrxARSONumberGroup);
        //            }

        //            if (historySources.Any())
        //            {
        //                var historyEntities = historySources.Select(x => new logARActivityHistory
        //                {
        //                    logARActivityID = x.LogARActivityID,
        //                    trxARSONumberGroupID = x.TrxARSONumberGroup.ID,
        //                    trxInvoiceID = invoice.ID,
        //                    Remark = "CN Invoice",
        //                    mstARActivityStatusID = nextStatusID,
        //                    IsActive = true,
        //                    CreatedBy = currentUser.UserId,
        //                    CreatedDate = DateTime.UtcNow
        //                }).ToList();

        //                await logARActivityHistoryService.AddBulkAsync(uowAR, historyEntities);
        //            }

        //            processed++;
        //            batchCounter++;

        //            int percent = (processed * 100) / total;

        //            progress?.Report((
        //                percent,
        //                $"Processing Invoice {processed}/{total} : {invoice.InvoiceNumber}"
        //            ));

        //            if (batchCounter >= batchSize)
        //            {
        //                await uowAR.SaveChangesAsync();
        //                await uowAR.CommitAsync();
        //                await uowAR.BeginTransactionAsync();

        //                batchCounter = 0;
        //            }
        //        }

        //        if (batchCounter > 0)
        //        {
        //            await uowAR.SaveChangesAsync();
        //            await uowAR.CommitAsync();
        //        }

        //        progress?.Report((100, "AR Payment Bulky process completed"));
        //    }
        //    catch
        //    {
        //        await uowAR.RollbackAsync();
        //        progress?.Report((-1, "ERROR While Processing Data!"));
        //        throw;
        //    }
        //}
    }
}
