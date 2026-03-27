using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidationBulky;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.BAPSValidation;
using ARSystem.Domain.Models.ViewModels.BAPSValidationBulky;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.BAPSValidationBulky
{
    public class BAPSValidationBulkyRequestService : IBAPSValidationBulkyRequestService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly CurrentUser _user;
        private readonly IApplicationContext _applicationContext;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConnectionMultiplexer _redis;

        public BAPSValidationBulkyRequestService(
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

        public async Task<bool> CreateBulky(
            vmBAPSValidationBulkyRequest post,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message)> progress,
            byte[]? fileBytes,
            string? originalFileName)
        {
            if (post == null || post.SODatas == null || post.SODatas.Count == 0)
                throw new Exception("No data found in bulky request.");

            var db = _redis.GetDatabase();

            string? fullFilePath = null;
            string? relativePath = null;
            string? fileNameOnly = null;

            // ===== REDIS LOCKING =====
            var lockKeys = post.SODatas
                .Select(so => $"BAPSLock:{so.SONumber}:{post.SIRO}:{post.BAPSTypeID}")
                .Distinct()
                .ToList();

            var acquiredKeys = new List<string>();

            foreach (var key in lockKeys)
            {
                bool acquired = await db.StringSetAsync(
                    key,
                    "locked",
                    TimeSpan.FromMinutes(30),
                    When.NotExists);

                if (!acquired)
                {
                    foreach (var ak in acquiredKeys)
                        await db.KeyDeleteAsync(ak);

                    throw new Exception(
                        "Batch cannot be processed because some SONumber+SIRO+BAPSType is already being processed.");
                }

                acquiredKeys.Add(key);
            }

            try
            {
                var currentUser = contextData.User as CurrentUser;

                using var scope = _scopeFactory.CreateScope();
                var scopedAppContext = scope.ServiceProvider
                    .GetRequiredService<IApplicationContext>();

                scopedAppContext.SetRunContext(
                    currentUser,
                    contextData.CompanyGroupID,
                    contextData.CompanyID,
                    contextData.CompanyGroupName);

                var logARActivityService =
                    scope.ServiceProvider.GetRequiredService<IlogARActivityService>();
                var trxARSONumberGroupService =
                    scope.ServiceProvider.GetRequiredService<ItrxARSONumberGroupService>();
                var logARActivityHistoryService =
                    scope.ServiceProvider.GetRequiredService<IlogARActivityHistoryService>();
                var trxRABAPSValidationService =
                    scope.ServiceProvider.GetRequiredService<ItrxRABAPSValidationService>();
                var trxRABAPSService =
                    scope.ServiceProvider.GetRequiredService<ItrxRABAPSService>();
                var trxRAFirstInvoiceService =
                    scope.ServiceProvider.GetRequiredService<ItrxRAFirstInvoiceService>();
                var trxARDocumentService =
                    scope.ServiceProvider.GetRequiredService<ItrxARDocumentService>();

                using var uowAR =
                    _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);

                int total = post.SODatas.Count;
                int processed = 0;
                var bapsValidationIDs = new List<long>();

                await uowAR.BeginTransactionAsync();

                try
                {
                    foreach (var so in post.SODatas)
                    {
                        var logARActivityId = await logARActivityService
                            .GetListAsIQueryable(uowAR)
                            .Where(x => x.SONumber == so.SONumber)
                            .Select(x => x.ID)
                            .FirstOrDefaultAsync();

                        var trxARSONumberGroup = new trxARSONumberGroup
                        {
                            SONumber = so.SONumber,
                            SIRO = post.SIRO,
                            mstBAPSTypeID = post.BAPSTypeID,
                            mstARActivityStatusID = 5
                        };

                        await trxARSONumberGroupService.AddAsync(uowAR, trxARSONumberGroup);
                        await uowAR.SaveChangesAsync();

                        await logARActivityHistoryService.AddAsync(
                            uowAR,
                            new logARActivityHistory
                            {
                                logARActivityID = logARActivityId,
                                trxARSONumberGroupID = trxARSONumberGroup.ID,
                                Remark = "Create New BAPS Bulky",
                                mstARActivityStatusID = 5
                            });

                        await uowAR.SaveChangesAsync();

                        var validation = new trxRABAPSValidation
                        {
                            logARActivityID = logARActivityId,
                            STIPID = so.STIPID,
                            SiteID = so.SiteID,
                            trxARSONumberGroupID = trxARSONumberGroup.ID,
                            ProductID = post.ProductID,
                            CustomerID = post.CustomerID,
                            CompanyID = post.CompanyID
                        };

                        await trxRABAPSValidationService.AddAsync(uowAR, validation);
                        await uowAR.SaveChangesAsync();

                        bapsValidationIDs.Add(validation.ID);

                        await trxRABAPSService.AddAsync(
                            uowAR,
                            new trxRABAPS
                            {
                                trxRABAPSValidationID = validation.ID,
                                BAPSNumber = post.Detail.BAPSNo,
                                SiteIDCustomer = so.SiteIDCustomer,
                                SiteNameCustomer = so.SiteNameCustomer,
                                BAPSDate = post.Detail.BAPSDate,
                                StartLeaseDate = post.Detail.StartLeaseDate,
                                EndLeaseDate = post.Detail.EndLeaseDate,
                                Remark = post.Detail.Remark
                            });

                        await uowAR.SaveChangesAsync();

                        await trxRAFirstInvoiceService.AddAsync(
                            uowAR,
                            new trxRAFirstInvoice
                            {
                                trxRABAPSValidationID = validation.ID,
                                mstRAInvoiceTermTypeID = post.Detail.InvoiceTermTypeID,
                                mstCompanyInvoiceID = post.Detail.CompanyInvoiceID,
                                mstCustomerInvoiceID = post.Detail.CustomerInvoiceID,
                                FirstInvoiceStartDate = post.Detail.FirstInvoiceStartDate,
                                FirstInvoiceEndDate = post.Detail.FirstInvoiceEndDate,
                                BaseLeaseCurrency = post.Detail.BaseLeaseCurrency,
                                BaseLeasePrice = post.Detail.BaseLeasePrice,
                                ServiceCurrency = post.Detail.ServiceCurrency,
                                ServicePrice = post.Detail.ServicePrice,
                                TotalAmount = post.Detail.TotalAmount
                            });

                        await uowAR.SaveChangesAsync();

                        processed++;
                        int percent = (processed * 100) / total;

                        progress?.Report((
                            percent,
                            $"Processing SONumber : {so.SONumber}"
                        ));
                    }

                    // ===== FILE SAVE =====
                    if (fileBytes != null && bapsValidationIDs.Any())
                    {
                        string folderPath =
                            HostingHelper.GetFolderPathByEnvironment("RA", "NewBAPS");

                        Directory.CreateDirectory(folderPath);

                        fullFilePath =
                            FileHelper.GenerateFilePath(folderPath, originalFileName);

                        await File.WriteAllBytesAsync(fullFilePath, fileBytes);

                        string search = $"{Path.DirectorySeparatorChar}RA{Path.DirectorySeparatorChar}";
                        int idx = fullFilePath.IndexOf(search, StringComparison.OrdinalIgnoreCase);

                        relativePath = idx >= 0
                            ? fullFilePath.Substring(idx).Replace("\\", "/")
                            : fullFilePath.Replace("\\", "/");

                        if (!relativePath.StartsWith("/"))
                            relativePath = "/" + relativePath;

                        fileNameOnly = Path.GetFileName(fullFilePath);

                        foreach (var id in bapsValidationIDs)
                        {
                            await trxARDocumentService.AddAsync(
                                uowAR,
                                new trxARDocument
                                {
                                    trxID = id.ToString(),
                                    Modul = "NewBAPS",
                                    OriginalFileName = originalFileName,
                                    FileName = fileNameOnly,
                                    FilePath = relativePath
                                });
                        }

                        await uowAR.SaveChangesAsync();
                    }

                    await uowAR.CommitAsync();
                    return true;
                }
                catch (Exception ex)
                {
                    await uowAR.RollbackAsync();

                    if (!string.IsNullOrEmpty(fullFilePath) && File.Exists(fullFilePath))
                        File.Delete(fullFilePath);

                    progress?.Report((-1, $"ERROR While Processing Data!"));

                    throw; 
                }
            }
            finally
            {
                foreach (var key in acquiredKeys)
                    await db.KeyDeleteAsync(key);
            }
        }


        public async Task<logARActivityHistory> Update(vmBAPSValidationBulkyRequest post)
        {
            var uowAR = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
            await uowAR.BeginTransactionAsync();

            try
            {
                var logARActivityService = _serviceProvider.GetRequiredService<IlogARActivityService>();
                var logARActivityHistoryService = _serviceProvider.GetRequiredService<IlogARActivityHistoryService>();
                var trxARSONumberGroupService = _serviceProvider.GetRequiredService<ItrxARSONumberGroupService>();
                var trxRABAPSValidationService = _serviceProvider.GetRequiredService<ItrxRABAPSValidationService>();
                var trxRABAPSService = _serviceProvider.GetRequiredService<ItrxRABAPSService>();
                var trxRAFirstInvoiceService = _serviceProvider.GetRequiredService<ItrxRAFirstInvoiceService>();
                var trxARDocumentService = _serviceProvider.GetRequiredService<ItrxARDocumentService>();

                //var SONumber = await trxARSONumberGroupService
                //    .GetListAsIQueryable(uowAR)
                //    .Where(x => x.ID == post.trxARSONumberGroupID)
                //    .Select(x => x.SONumber)
                //    .FirstOrDefaultAsync();

                var existingTrxARSONumberGroup = await trxARSONumberGroupService.GetByPKAsync(post.trxARSONumberGroupID);

                if (existingTrxARSONumberGroup != null)
                {
                    existingTrxARSONumberGroup.mstARActivityStatusID = 5;
                    existingTrxARSONumberGroup.UpdatedBy = _user.UserId;
                    existingTrxARSONumberGroup.UpdatedDate = DateTime.Now;
                };

                await trxARSONumberGroupService.UpdateAsync(uowAR, existingTrxARSONumberGroup);
                await uowAR.SaveChangesAsync();

                var logARActivityId = await logARActivityService
                       .GetListAsIQueryable(uowAR)
                       .Where(x => x.SONumber == existingTrxARSONumberGroup.SONumber)
                       .Select(x => x.ID)
                       .FirstOrDefaultAsync();

                var logARActivityHistory = new logARActivityHistory
                {
                    logARActivityID = logARActivityId,
                    trxARSONumberGroupID = post.trxARSONumberGroupID,
                    Remark = "Update New BAPS Bulky",
                    mstARActivityStatusID = 5
                };

                await logARActivityHistoryService.AddAsync(uowAR, logARActivityHistory);
                await uowAR.SaveChangesAsync();

                var existingTrxRABAPSValidation = await trxRABAPSValidationService.GetListAsIQueryable(uowAR)
                        .FirstOrDefaultAsync(x => x.trxARSONumberGroupID == post.trxARSONumberGroupID);

                //existingTrxRABAPSValidation.mstARActivityStatusID = 5;
                existingTrxRABAPSValidation.UpdatedDate = DateTime.Now;
                existingTrxRABAPSValidation.UpdatedBy = _user.UserId;

                await trxRABAPSValidationService.UpdateAsync(uowAR, existingTrxRABAPSValidation);
                await uowAR.SaveChangesAsync();

                var existingTrxRABAPS = await trxRABAPSService.GetListAsIQueryable(uowAR)
                       .FirstOrDefaultAsync(x => x.trxRABAPSValidationID == existingTrxRABAPSValidation.ID);

                existingTrxRABAPS.BAPSNumber = post.Detail.BAPSNo;
                existingTrxRABAPS.BAPSDate = post.Detail.BAPSDate;
                existingTrxRABAPS.StartLeaseDate = post.Detail.StartLeaseDate;
                existingTrxRABAPS.EndLeaseDate = post.Detail.EndLeaseDate;
                existingTrxRABAPS.Remark = post.Detail.Remark;
                existingTrxRABAPS.UpdatedDate = DateTime.Now;
                existingTrxRABAPS.UpdatedBy = _user.UserId;

                await trxRABAPSService.UpdateAsync(uowAR, existingTrxRABAPS);
                await uowAR.SaveChangesAsync();

                var existingTrxRAFirstInvoice = await trxRAFirstInvoiceService.GetListAsIQueryable(uowAR)
                        .FirstOrDefaultAsync(x => x.trxRABAPSValidationID == existingTrxRABAPSValidation.ID);

                existingTrxRAFirstInvoice.mstRAInvoiceTermTypeID = post.Detail.InvoiceTermTypeID;
                existingTrxRAFirstInvoice.mstCompanyInvoiceID = post.Detail.CompanyInvoiceID;
                existingTrxRAFirstInvoice.mstCustomerInvoiceID = post.Detail.CustomerInvoiceID;
                existingTrxRAFirstInvoice.FirstInvoiceStartDate = post.Detail.FirstInvoiceStartDate;
                existingTrxRAFirstInvoice.FirstInvoiceEndDate = post.Detail.FirstInvoiceEndDate;
                existingTrxRAFirstInvoice.BaseLeaseCurrency = post.Detail.BaseLeaseCurrency;
                existingTrxRAFirstInvoice.BaseLeasePrice = post.Detail.BaseLeasePrice;
                existingTrxRAFirstInvoice.ServiceCurrency = post.Detail.ServiceCurrency;
                existingTrxRAFirstInvoice.ServicePrice = post.Detail.ServicePrice;
                existingTrxRAFirstInvoice.TotalAmount = post.Detail.TotalAmount;

                await trxRAFirstInvoiceService.UpdateAsync(uowAR, existingTrxRAFirstInvoice);
                await uowAR.SaveChangesAsync();

                if (post.DocumentBAPS != null)
                {
                    var existingDocuments = await trxARDocumentService
                        .GetListAsIQueryable(uowAR)
                        .Where(x =>
                            x.trxID == post.trxARSONumberGroupID.ToString() &&
                            x.Modul == "NewBAPS" &&
                            x.IsActive == true
                        )
                        .ToListAsync();

                    if (existingDocuments.Any())
                    {
                        foreach (var doc in existingDocuments)
                        {
                            doc.IsActive = false;
                            doc.UpdatedBy = _user.UserId;
                            doc.UpdatedDate = DateTime.Now;

                            await trxARDocumentService.UpdateAsync(uowAR, doc);
                        }

                        await uowAR.SaveChangesAsync();
                    }

                    var file = post.DocumentBAPS;

                    string folderPath = HostingHelper.GetFolderPathByEnvironment("RA", "NewBAPS");
                    string fullFilePath = FileHelper.GenerateFilePath(folderPath, file.FileName);

                    await FileHelper.SaveFileAsync(file, fullFilePath);

                    string searchString = Path.DirectorySeparatorChar + "RA" + Path.DirectorySeparatorChar;
                    int index = fullFilePath.IndexOf(searchString, StringComparison.OrdinalIgnoreCase);

                    string relativePath = fullFilePath.Substring(index).Replace("\\", "/");
                    if (!relativePath.StartsWith("/"))
                        relativePath = "/" + relativePath;

                    var newDocument = new trxARDocument()
                    {
                        trxID = existingTrxRABAPSValidation.ID.ToString(),
                        Modul = "NewBAPS",
                        OriginalFileName = file.FileName,
                        FileName = Path.GetFileName(fullFilePath),
                        FilePath = relativePath,
                        IsActive = true,
                        CreatedBy = _user.UserId,
                        CreatedDate = DateTime.Now
                    };

                    await trxARDocumentService.AddAsync(uowAR, newDocument);
                    await uowAR.SaveChangesAsync();
                }

                await uowAR.CommitAsync();
                return logARActivityHistory;
            }
            catch
            {
                await uowAR.RollbackAsync();
                throw;
            }
        }
    }
}