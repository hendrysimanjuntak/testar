using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAUKReview;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.BAUKReview;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.BAUKReview
{
    public class BAUKReviewRequestService(
        IUnitOfWorkFactory unitOfWorkFactory,
        IServiceProvider serviceProvider,
        IApplicationContext applicationContext
    ) : IBAUKReviewRequestService
    {
        private readonly CurrentUser _user = applicationContext.User;

        #region Create
        public async Task<logARActivity> Create(vmNewBapsBAUKReview data)
        {
            bool isApprove = data.Action?.Equals("2", StringComparison.OrdinalIgnoreCase) == true;

            var uowAR = unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
            var uowTBGSys = unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBiGSys);

            await uowAR.BeginTransactionAsync();
            await uowTBGSys.BeginTransactionAsync();

            var trxBaukDocumentService = serviceProvider.GetRequiredService<ItrxBAUKDocumentService>();
            var trxBaukOperatorService = serviceProvider.GetRequiredService<ItrxBAUKOperatorService>();
            var syncStagingService = serviceProvider.GetRequiredService<ISyncStagingBaukDocumentService>();
            var mstOrderService = serviceProvider.GetRequiredService<ImstOrderService>();
            var trxStipService = serviceProvider.GetRequiredService<ItrxSTIPService>();
            var mstStipService = serviceProvider.GetRequiredService<ImstSTIPService>();
            var trxProjectActivityService = serviceProvider.GetRequiredService<ItrxProjectActivityService>();

            var logARActivityService = serviceProvider.GetRequiredService<IlogARActivityService>();
            var logARActivityHistoryService = serviceProvider.GetRequiredService<IlogARActivityHistoryService>();
            var trxRABAUKReviewService = serviceProvider.GetRequiredService<ItrxRABAUKReviewService>();
            var trxRABAUKCheckListService = serviceProvider.GetRequiredService<ItrxRABAUKCheckListService>();
            var trxRABAUKReviewHardCopyService = serviceProvider.GetRequiredService<ItrxRABAUKReviewHardCopyService>();

            try
            {
                // --- Step 1: Mapping ke TBGSys ---
                var trxBaukDocument = await trxBaukDocumentService.GetListAsIQueryable(uowTBGSys)
                    .FirstOrDefaultAsync(x => x.SONumber == data.SONumber);

                if (trxBaukDocument != null)
                {
                    pMappingtrxBAUKDocument(trxBaukDocument, data, isApprove);
                    await trxBaukDocumentService.UpdateAsync(uowTBGSys, trxBaukDocument);
                }

                var trxBaukOperator = await trxBaukOperatorService.GetListAsIQueryable(uowTBGSys)
                    .FirstOrDefaultAsync(x => x.SONumber == data.SONumber);

                if (trxBaukOperator != null)
                {
                    pMappingtrxBAUKOperator(trxBaukOperator, data, isApprove);
                    await trxBaukOperatorService.UpdateAsync(uowTBGSys, trxBaukOperator);
                }

                var syncStagingBaukDocumentData = pMappingSyncStagingBaukDocument(data, isApprove);
                await syncStagingService.AddAsync(uowAR, syncStagingBaukDocumentData);

                var condition = await (
                    from o in mstOrderService.GetListAsIQueryable(uowTBGSys)
                    join ts in trxStipService.GetListAsIQueryable(uowTBGSys)
                        on o.SONumber equals ts.SONumber into tsJoin
                    from ts in tsJoin.DefaultIfEmpty()
                    join ms in mstStipService.GetListAsIQueryable(uowTBGSys)
                        on ts.STIPID equals ms.STIPID into msJoin
                    from ms in msJoin.DefaultIfEmpty()
                    where o.SONumber == data.SONumber
                    select new
                    {
                        ProductID = o.ProductID,
                        StipCode = ms.STIPCode
                    }
                ).FirstOrDefaultAsync();

                var map = isApprove ? ApproveMap : RejectMap;
                if (condition?.ProductID is int productId && map.TryGetValue(productId, out var config))
                {
                    var projectActivity = await trxProjectActivityService.GetListAsIQueryable(uowTBGSys)
                        .FirstOrDefaultAsync(x => x.SONumber == data.SONumber
                                               && x.ProjectActivityProductID == config.ProductActivityID);

                    if (projectActivity != null)
                        ApplyMappingProjectActivity(projectActivity, trxBaukDocument, productId, condition?.StipCode, isApprove);
                    else if (!isApprove)
                    {
                        trxBaukDocument.DocStatus = "R";
                        trxBaukDocument.CheckedByRA = false;
                        trxBaukDocument.UpdatedBy = _user.UserId;
                        trxBaukDocument.UpdatedDate = DateTime.Now;
                    }

                    if (projectActivity != null)
                        await trxProjectActivityService.UpdateAsync(uowTBGSys, projectActivity);

                    //await uowTBGSys.SaveChangesAsync();
                }

                // --- Step 2: Insert ke logARActivity ---
                var logARActivity = new logARActivity
                {
                    SONumber = data.SONumber,
                    MstARActivityStatusGroupID = 1,
                    MstARModuleID = 1,
                    CreatedBy = _user.UserId,
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                await logARActivityService.AddAsync(uowAR, logARActivity);
                await uowAR.SaveChangesAsync();

                // --- Step 3: Insert ke logARActivityHistory ---
                var logARActivityHistory = new logARActivityHistory
                {
                    logARActivityID = logARActivity.ID,
                    trxARSONumberGroupID = null,
                    mstARActivityStatusID = isApprove ? 2 : 3, // 1 approve, 2 reject
                    Remark = data.Remarks,
                    CreatedBy = _user.UserId,
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                await logARActivityHistoryService.AddAsync(uowAR, logARActivityHistory);
                await uowAR.SaveChangesAsync();

                // --- Step 4: Insert trxRABAUKReview ---
                var trxRABAUKReview = new trxRABAUKReview
                {
                    LogARActivityID = logARActivity.ID,
                    SONumber = data.SONumber,
                    MstARActivityStatusID = logARActivityHistory.mstARActivityStatusID, // 2 approve, 3 reject
                    CreatedBy = _user.UserId,
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                await trxRABAUKReviewService.AddAsync(uowAR, trxRABAUKReview);
                await uowAR.SaveChangesAsync();

                // --- Step 5: HardCopy ---
                if (data.bAUKReviewHardCopy != null)
                {
                    var trxRABAUKReviewHardCopy = new trxRABAUKReviewHardCopy
                    {
                        TrxBAUKReviewID = trxRABAUKReview.ID,
                        PICReceive = data.bAUKReviewHardCopy.PICReceive,
                        ReceiveDate = data.bAUKReviewHardCopy.ReceiveDate,
                        MstRAActionBAUKReviewHardCopyID = data.bAUKReviewHardCopy.ActionID,
                        Remark = data.bAUKReviewHardCopy.Remark,
                        CreatedBy = _user.UserId,
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    };

                    await trxRABAUKReviewHardCopyService.AddAsync(uowAR, trxRABAUKReviewHardCopy);
                    await uowAR.SaveChangesAsync();
                }

                // --- Step 6: CheckList ---
                if (data.DocumentCheck != null && data.DocumentCheck.Any())
                {
                    var trxRABAUKCheckList = data.DocumentCheck.Select(doc => new trxRABAUKCheckList
                    {
                        TrxBAUKReviewID = trxRABAUKReview.ID,
                        MstRACheckListDocumentTypeID = doc.CheckListType,
                        Remark = doc.Remark,
                        CreatedBy = _user.UserId,
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    }).ToList();

                    await trxRABAUKCheckListService.AddBulkAsync(uowAR, trxRABAUKCheckList);
                    await uowAR.SaveChangesAsync();
                }

                // --- Commit ---
                await uowTBGSys.CommitAsync();
                await uowAR.CommitAsync();

                return logARActivity;
            }
            catch(Exception ex)
            {
                await uowTBGSys.RollbackAsync();
                await uowAR.RollbackAsync();
                throw;
            }
        }
        #endregion

        #region Helper Mapping
        private void ApplyMappingProjectActivity(
            trxProjectActivity projectActivity,
            trxBAUKDocument trxBaukDocument,
            int? productId,
            string stipCode,
            bool isApprove)
        {
            var map = isApprove ? ApproveMap : RejectMap;

            if (productId.HasValue && map.TryGetValue(productId.Value, out var config))
            {
                projectActivity.ActualProjectActivitySubProductID = config.SubProductID;
                projectActivity.ProjectActivityProductID = config.ProductActivityID;

                if (isApprove)
                    projectActivity.FinishActual = DateTime.Now;
                else
                {
                    trxBaukDocument.DocStatus = "R";
                    trxBaukDocument.CheckedByRA = false;
                    trxBaukDocument.UpdatedBy = _user.UserId;
                    trxBaukDocument.UpdatedDate = DateTime.Now;
                }
            }

            if (stipCode == "STIP 2")
            {
                projectActivity.ActualProjectActivitySubProductID = 398;
                projectActivity.ProjectActivityProductID = 140;
            }
            else if (stipCode == "STIP 3")
            {
                projectActivity.ActualProjectActivitySubProductID = isApprove ? 404 : 402;
                projectActivity.ProjectActivityProductID = 146;
            }
        }

        private SyncStagingBaukDocument pMappingSyncStagingBaukDocument(vmNewBapsBAUKReview data, bool isApprove)
        {
            return new SyncStagingBaukDocument
            {
                SONumber = data.SONumber,
                DocStatus = isApprove ? "A" : "P",
                CheckedBaps = isApprove ? "1" : "0",
                StsDoc = isApprove ? "BAPS" : "BAUK",
                ModifiedDate = DateTime.Now,
                ModifiedBy = _user.EmployeeID
            };
        }

        private void pMappingtrxBAUKDocument(trxBAUKDocument entity, vmNewBapsBAUKReview data, bool isApprove)
        {
            entity.DocStatus = isApprove ? "A" : "P";
            entity.CheckedByRA = isApprove;
            entity.UpdatedDate = DateTime.Now;
            entity.UpdatedBy = _user.EmployeeID;
        }

        private void pMappingtrxBAUKOperator(trxBAUKOperator entity, vmNewBapsBAUKReview data, bool isApprove)
        {
            if (isApprove)
            {
                entity.BAUKDone = DateTime.Now;
                entity.BAUKDetailPICAID = 19;
            }
            else
            {
                entity.IsRejectedByRA = true;
                entity.BAUKDetailPICAID = 17;
            }

            entity.UpdatedDate = DateTime.Now;
            entity.UpdatedBy = _user.EmployeeID;
        }
        #endregion

        #region Mapping Dictionary
        private static readonly Dictionary<int, (int SubProductID, int ProductActivityID)> ApproveMap = new()
        {
            { 1,   (75, 25) },
            { 2,   (111, 35) },
            { 11,  (185, 65) },
            { 15,  (224, 81) },
            { 18,  (280, 104) },
            { 17,  (307, 114) },
            { 45,  (462, 163) },
            { 79,  (526, 179) },
            { 83,  (704, 223) },
            { 101, (400, 140) },
        };

        private static readonly Dictionary<int, (int SubProductID, int ProductActivityID)> RejectMap = new()
        {
            { 1,   (73, 25) },
            { 2,   (109, 35) },
            { 11,  (183, 65) },
            { 15,  (222, 81) },
            { 18,  (278, 104) },
            { 17,  (305, 114) },
            { 45,  (460, 163) },
            { 79,  (524, 179) },
            { 83,  (702, 223) },
            { 101, (398, 140) },
        };
        #endregion
    }
}
