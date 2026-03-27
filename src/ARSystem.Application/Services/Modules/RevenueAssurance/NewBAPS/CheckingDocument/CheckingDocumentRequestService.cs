using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.CheckingDocument;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBiGSys;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.CheckingDocument;
using ARSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.CheckingDocument
{
    public class CheckingDocumentRequestService(
        IUnitOfWorkFactory unitOfWorkFactory,
        IServiceProvider serviceProvider,
        IApplicationContext applicationContext) : ICheckingDocumentRequestService
    {
        private readonly CurrentUser _user = applicationContext.User;
        #region Create
        public async Task<trxRALogActivity> Create(vmNewBapsCheckingDocument data)
        {
            bool isApprove = data.Action?.Equals("14", StringComparison.OrdinalIgnoreCase) == true;

            var uowAR = unitOfWorkFactory.Create();
            var uowTBGSys = unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBiGSys);

            await uowTBGSys.BeginTransactionAsync();
            await uowAR.BeginTransactionAsync();

            var trxBaukDocumentService = serviceProvider.GetRequiredService<ItrxBAUKDocumentService>();
            var trxBaukOperatorService = serviceProvider.GetRequiredService<ItrxBAUKOperatorService>();
            var syncStagingService = serviceProvider.GetRequiredService<ISyncStagingBaukDocumentService>();
            var mstOrderService = serviceProvider.GetRequiredService<ImstOrderService>();
            var trxStipService = serviceProvider.GetRequiredService<ItrxSTIPService>();
            var mstStipService = serviceProvider.GetRequiredService<ImstSTIPService>();
            var trxProjectActivityService = serviceProvider.GetRequiredService<ItrxProjectActivityService>();
            var logPRJIntersiteLengthService = serviceProvider.GetRequiredService<IlogPRJIntersiteLengthService>();
            var trxATPService = serviceProvider.GetRequiredService<ItrxATPService>();
            var trxRADocumentCheckingTypeService = serviceProvider.GetRequiredService<ItrxRADocumentCheckingTypeService>();
            var trxReceiveDocumentBAUKService = serviceProvider.GetRequiredService<ItrxReceiveDocumentBAUKService>();
            var trxRANewBapsActivityService = serviceProvider.GetRequiredService<ItrxRANewBapsActivityService>();
            var trxRALogActivityService = serviceProvider.GetRequiredService<ItrxRALogActivityService>();
            var mstCompanyService = serviceProvider.GetRequiredService<ImstCompanyService>();

            trxRALogActivity? trxRALogActivity = null;

            try
            {
                var trxBaukDocument = await trxBaukDocumentService.GetListAsIQueryable(uowTBGSys)
                    .FirstOrDefaultAsync(x => x.SONumber == data.SoNumber);

                if (trxBaukDocument != null)
                    pMappingtrxBAUKDocument(trxBaukDocument, data, isApprove);

                var trxBaukOperator = await trxBaukOperatorService.GetListAsIQueryable(uowTBGSys)
                    .FirstOrDefaultAsync(x => x.SONumber == data.SoNumber);

                if (trxBaukOperator != null)
                    pMappingtrxBAUKOperator(trxBaukOperator, data, isApprove);

                var syncStagingBaukDocumentData = pMappingSyncStagingBaukDocument(data, isApprove);
                await syncStagingService.AddAsync(uowAR, syncStagingBaukDocumentData);

                var companyID = await mstCompanyService.GetListAsIQueryable(uowAR)
                    .Where(x => x.CompanyAlias == data.CompanyAlias)
                    .Select(x => x.CompanyID)
                    .FirstOrDefaultAsync();

                var condition = await (
                    from o in mstOrderService.GetListAsIQueryable(uowTBGSys)
                    join ts in trxStipService.GetListAsIQueryable(uowTBGSys)
                        on o.SONumber equals ts.SONumber into tsJoin
                    from ts in tsJoin.DefaultIfEmpty()
                    join ms in mstStipService.GetListAsIQueryable(uowTBGSys)
                        on ts.STIPID equals ms.STIPID into msJoin
                    from ms in msJoin.DefaultIfEmpty()
                    where o.SONumber == data.SoNumber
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
                        .FirstOrDefaultAsync(x => x.SONumber == data.SoNumber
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
                }


                // --- trxRADocumentCheckingType ---
                var trxRADocumentCheckingType = data.DocumentCheck?.Select(doc => new trxRADocumentCheckingType
                {
                    SONumber = doc.SoNumber,
                    DocumentID = doc.DocumentId,
                    mstRAActivityID = int.Parse(data.MstRAActivityID),
                    CheckType = doc.CheckListType,
                    CheckTypeName = doc.CheckListName,
                    Remark = doc.Remark,
                    CreatedBy = _user.UserId,
                    CreatedDate = DateTime.Now
                }).ToList();

                // --- trxReceiveDocumentBAUK ---
                var trxReceiveDocumentBAUK = new trxReceiveDocumentBAUK
                {
                    SONumber = data.SoNumber,
                    SiteID = data.SiteID,
                    CustomerName = data.CustomerID,
                    StatusDocument = data.ValidationAction,
                    CreatedDate = DateTime.Now
                };
                await trxReceiveDocumentBAUKService.AddAsync(uowAR, trxReceiveDocumentBAUK);

                // --- Update/Create trxRANewBapsActivity jika approve ---
                if (isApprove)
                {
                    var ranActivity = new trxRANewBapsActivity
                    {
                        mstRAActivityID = int.Parse(data.MstRAActivityID),
                        SONumber = data.SoNumber,
                        BapsInput = false,
                        BapsPrint = false,
                        BapsValidation = false,
                        CheckListDoc = true,
                        IsActive = true,
                        MstCompanyID = companyID
                    };
                    var existingActivity = await trxRANewBapsActivityService.GetByPKAsync(
                        0,                  
                        data.SoNumber,
                        data.SIRO,
                        data.BapsType,
                        data.PowerType
                    );

                    if (existingActivity == null)
                    {
                        ranActivity.CreatedBy = _user.UserId;
                        ranActivity.CreatedDate = DateTime.Now;
                        await trxRANewBapsActivityService.AddAsync(uowAR, ranActivity);
                    }
                    else
                    {
                        ranActivity.UpdatedBy = _user.UserId;
                        ranActivity.UpdatedDate = DateTime.Now;
                        await trxRANewBapsActivityService.UpdateAsync(uowAR, ranActivity);
                    }

                    trxRALogActivity = new trxRALogActivity
                    {
                        Label = "Approve Document Checklist",
                        LogDate = DateTime.Now,
                        LogState = true,
                        mstRAActivityID = Int32.Parse(data.MstRAActivityID),
                        Remarks = "Approve Document Checklist, SONumber : " + data.SoNumber + ". Reason : " + data.Remarks,
                        TransactionID = 0,
                        UserID = _user.UserId,
                        SONumber = data.SoNumber
                    };
                    await trxRALogActivityService.AddAsync(uowAR, trxRALogActivity);
                }
                else
                {
                    trxRALogActivity = new trxRALogActivity
                    {
                        Label = "Reject Document Checklist",
                        LogDate = DateTime.Now,
                        LogState = true,
                        mstRAActivityID = Int32.Parse(data.MstRAActivityID),
                        Remarks = "Reject Document Checklist, SONumber : " + data.SoNumber + ". Reason : " + data.Remarks,
                        TransactionID = 0,
                        UserID = _user.UserId,
                        SONumber = data.SoNumber
                    };
                    await trxRALogActivityService.AddAsync(uowAR, trxRALogActivity);
                }

                if (trxBaukDocument != null)
                    await trxBaukDocumentService.UpdateAsync(uowTBGSys, trxBaukDocument);

                if (trxBaukOperator != null)
                    await trxBaukOperatorService.UpdateAsync(uowTBGSys, trxBaukOperator);

                if (trxRADocumentCheckingType != null && trxRADocumentCheckingType.Any())
                    await trxRADocumentCheckingTypeService.AddBulkAsync(uowAR, trxRADocumentCheckingType);

                await uowTBGSys.SaveChangesAsync();
                await uowAR.SaveChangesAsync();

                await uowTBGSys.CommitAsync();
                await uowAR.CommitAsync();

                return trxRALogActivity;
            }
            catch (Exception ex)
            {
                await uowTBGSys.RollbackAsync();
                await uowAR.RollbackAsync();
                throw;
            }
        }
        #endregion

        #region email
        private async Task pEmailAsync(vwRANewCheckingDocument data)
        {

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
                {
                    projectActivity.FinishActual = DateTime.Now;
                }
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

        private SyncStagingBaukDocument pMappingSyncStagingBaukDocument(vmNewBapsCheckingDocument data, bool isApprove)
        {
            return new SyncStagingBaukDocument
            {
                SONumber = data.SoNumber,
                DocStatus = isApprove ? "A" : "P",
                CheckedBaps = isApprove ? "1" : "0",
                StsDoc = isApprove ? "BAPS" : "BAUK",
                ModifiedDate = DateTime.Now,
                ModifiedBy = _user.EmployeeID
            };
        }

        private void pMappingtrxBAUKDocument(trxBAUKDocument entity, vmNewBapsCheckingDocument data, bool isApprove)
        {
            entity.DocStatus = isApprove ? "A" : "P";
            entity.CheckedByRA = isApprove;
            entity.UpdatedDate = DateTime.Now;
            entity.UpdatedBy = _user.EmployeeID;
        }

        private void pMappingtrxBAUKOperator(trxBAUKOperator entity, vmNewBapsCheckingDocument data, bool isApprove)
        {
            if (isApprove)
            {
                entity.BAUKDone = DateTime.Now;
                entity.BAUKDetailPICAID = 19;
            }
            else
            {
                entity.IsRejectedByRA = true;
                //entity.RemarkRejectedByRA = data.Remarks;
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
