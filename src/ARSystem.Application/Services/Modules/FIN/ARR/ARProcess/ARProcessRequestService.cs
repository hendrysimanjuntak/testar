using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.ARR.ARProcess;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.ARProcess;
using ARSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.ARR.ARProcess
{
    public class ARProcessRequestService : IARProcessRequestService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly CurrentUser _user;
        private readonly IApplicationContext _applicationContext;
        private readonly IServiceScopeFactory _scopeFactory;

        public ARProcessRequestService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IServiceProvider serviceProvider,
            IApplicationContext applicationContext,
            IServiceScopeFactory scopeFactory)
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _serviceProvider = serviceProvider;
            _user = applicationContext.User;
            _applicationContext = applicationContext;
            _scopeFactory = scopeFactory;
        }

        public async Task<bool> UploadReceiptBulky(
            vmARProcessRequestReceipt post,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message)> progress,
            byte[]? fileBytes,
            string? originalFileName)
        {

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
            var trxARSONumberGroupService =
                scope.ServiceProvider.GetRequiredService<ItrxARSONumberGroupService>();
            var trxInvoiceTowerDetailService =
                scope.ServiceProvider.GetRequiredService<ItrxInvoiceTowerService>();
            var logARActivityService =
                scope.ServiceProvider.GetRequiredService<IlogARActivityService>();
            var logARActivityHistoryService =
                scope.ServiceProvider.GetRequiredService<IlogARActivityHistoryService>();
            var trxARProcessService =
                scope.ServiceProvider.GetRequiredService<ItrxARProcessService>();
            var trxARDocumentService =
                    scope.ServiceProvider.GetRequiredService<ItrxARDocumentService>();

            using var uowAR =
                _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

            int total = post.Invoices.Count;
            int processed = 0;
            var trxARProcessIDs = new List<long>();

            const int nextStatusID = 16; //Receipt Uploaded by AR Collection;

            progress?.Report((0, "Starting AR Process Receipt Bulky process..."));

            string? fullFilePath = null;
            string? relativePath = null;
            string? fileNameOnly = null;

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
                    var trxInvoice = await trxInvoiceService.GetByPKAsync(invoice.InvoiceID);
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

                    var trxARProcessData = await trxARProcessService
                         .GetListAsIQueryable(uowAR)
                         .AsNoTracking()
                         .Where(x => x.trxInvoiceID == invoice.InvoiceID)
                         .FirstOrDefaultAsync();

                    if (trxARProcessData != null)
                    {
                        trxARProcessData.ReceiptDate = DateTime.Now;
                        trxARProcessData.SubmitToCustomerDate = post.SubmitToCustomerDate;
                        trxARProcessData.PenaltyAmount = post.PenaltyAmount;
                        trxARProcessData.PICInternal = post.PICInternalID;
                        trxARProcessData.Remarks = post.Remarks;
                        trxARProcessData.UpdatedBy = currentUser.UserId;
                        trxARProcessData.UpdatedDate = DateTime.UtcNow;

                        await trxARProcessService.UpdateAsync(trxARProcessData);
                    }
                    else
                    {
                        trxARProcessData = new trxARProcess
                        {
                            trxInvoiceID = invoice.InvoiceID,
                            ReceiptDate = DateTime.Now,
                            SubmitToCustomerDate = post.SubmitToCustomerDate,
                            PenaltyAmount = post.PenaltyAmount,
                            PICInternal = post.PICInternalID,
                            Remarks = post.Remarks,
                            CreatedBy = currentUser.UserId,
                            CreatedDate = DateTime.UtcNow
                        };

                        await trxARProcessService.AddAsync(trxARProcessData);
                    }

                    //await uowAR.SaveChangesAsync();
                    trxARProcessIDs.Add(trxARProcessData.ID);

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

                        where a.trxInvoiceID == invoice.InvoiceID
                        select new
                        {
                            LogARActivityID = c.ID,
                            TrxARSONumberGroup = b
                        }
                    ).ToList();

                    foreach (var item in historySources)
                    {
                        item.TrxARSONumberGroup.mstARActivityStatusID = nextStatusID;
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
                            trxInvoiceID = invoice.InvoiceID,
                            Remark = "Submit AR Process Upload Receipt Bulky",
                            mstARActivityStatusID = nextStatusID,
                            CreatedDate = DateTime.UtcNow,
                            CreatedBy = _user.UserId,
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

                if (fileBytes != null && trxARProcessIDs.Any())
                {
                    string folderPath =
                        HostingHelper.GetFolderPathByEnvironment("ARR", "ARProcess");

                    Directory.CreateDirectory(folderPath);

                    fullFilePath =
                        FileHelper.GenerateFilePath(folderPath, originalFileName);

                    await File.WriteAllBytesAsync(fullFilePath, fileBytes);

                    string search = $"{Path.DirectorySeparatorChar}ARR{Path.DirectorySeparatorChar}";
                    int idx = fullFilePath.IndexOf(search, StringComparison.OrdinalIgnoreCase);

                    relativePath = idx >= 0
                        ? fullFilePath.Substring(idx).Replace("\\", "/")
                        : fullFilePath.Replace("\\", "/");

                    if (!relativePath.StartsWith("/"))
                        relativePath = "/" + relativePath;

                    fileNameOnly = Path.GetFileName(fullFilePath);

                    foreach (var id in trxARProcessIDs)
                    {
                        await trxARDocumentService.AddAsync(
                            uowAR,
                            new trxARDocument
                            {
                                trxID = id.ToString(),
                                Modul = "ARProcess",
                                OriginalFileName = originalFileName,
                                FileName = fileNameOnly,
                                FilePath = relativePath
                            });
                    }

                    //await uowAR.SaveChangesAsync();
                }
                await uowAR.SaveChangesAsync();
                await uowAR.CommitAsync();

                progress?.Report((100, "AR Process Receipt Bulky completed successfully"));
                return true;
            }
            catch (Exception ex)
            {
                await uowAR.RollbackAsync();
                progress?.Report((-1, $"ERROR: While Submitting Data"));
                throw;
            }
        }

        public async Task<bool> SubmitPICA(vmARProcessRequestPICA post)
        {
            var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
            await uowAR.BeginTransactionAsync();

            try
            {
                var trxInvoiceService = _serviceProvider.GetRequiredService<ItrxInvoiceService>();

                var logARActivityHistoryService = _serviceProvider.GetRequiredService<IlogARActivityHistoryService>();

                var logARActivityService = _serviceProvider.GetRequiredService<IlogARActivityService>();

                var trxARSONumberGroupService = _serviceProvider.GetRequiredService<ItrxARSONumberGroupService>();

                var trxARProcessCNPICAService = _serviceProvider.GetRequiredService<ItrxARProcessCNPICAService>();

                var trxInvoiceTowerDetailService = _serviceProvider.GetRequiredService<ItrxInvoiceTowerService>();

                var invoice =
                    await trxInvoiceService.GetByPKAsync(post.InvoiceID);

                int nextStatusId = post.PICATypeID == 10 ? 20 : 21;

                invoice.mstARActivityStatusID = nextStatusId;
                invoice.UpdatedBy = _user.UserId;
                invoice.UpdatedDate = DateTime.UtcNow;

                await trxInvoiceService.UpdateAsync(invoice);

                var trxARProcessCNPICA = new trxARProcessCNPICA
                {
                    trxInvoiceID = post.InvoiceID,
                    mstPICATypeID = post.PICATypeID,
                    mstPICAMajorID = post.PICAMajorID,
                    mstPICADetailID = post.PICADetailID,
                    Remarks = post.Remarks
                };

                await trxARProcessCNPICAService.AddAsync(uowAR, trxARProcessCNPICA);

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
                        Remark = "CN PICA AR Collection",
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
            catch (Exception ex)
            {
                await uowAR.RollbackAsync();
                throw;
            }
        }
    }
}
