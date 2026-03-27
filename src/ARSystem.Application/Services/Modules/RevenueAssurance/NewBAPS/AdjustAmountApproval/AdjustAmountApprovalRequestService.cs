using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.AdjustAmountApproval;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.AdjustAmountApproval;
using ARSystem.Infrastructure.Data;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.AdjustAmountApproval
{
    public class AdjustAmountApprovalRequestService(
        IUnitOfWorkFactory unitOfWorkFactory,
        IServiceProvider serviceProvider,
        IApplicationContext applicationContext): IAdjustAmountApprovalRequestService
    {
        private readonly CurrentUser _user = applicationContext.User;

        public async Task<bool> Approve(vmListApprovalIds request)
        {
            if (request == null || request.Ids == null || !request.Ids.Any())
                throw new ArgumentException("No IDs provided.");

            var uowAR = unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
            //var trxBAPSAdjustAmountService = serviceProvider.GetRequiredService<ItrxRABAPSAdjustAmountService>();
            var trxRABAPSAdjustAmountService = serviceProvider.GetRequiredService<ItrxRABAPSAdjustAmountService>();
            var trxRABAPSValidationService = serviceProvider.GetRequiredService<ItrxRABAPSValidationService>();
            var trxRAFirstInvoiceService = serviceProvider.GetRequiredService<ItrxRAFirstInvoiceService>();
            var trxARSONumberGroupService = serviceProvider.GetRequiredService<ItrxARSONumberGroupService>();
            var logARActivityService = serviceProvider.GetRequiredService<IlogARActivityService>();
            var logARActivityHistoryService = serviceProvider.GetRequiredService<IlogARActivityHistoryService>();

            await uowAR.BeginTransactionAsync();
            try
            {
                foreach (var Id in request.Ids)
                {
                    var trxBAPSAdjustAmount = await trxRABAPSAdjustAmountService.GetByPKAsync(Id);
                    if (trxBAPSAdjustAmount != null)
                    {
                        trxBAPSAdjustAmount.IsActive = false;
                        trxBAPSAdjustAmount.ApprovedDate = DateTime.Now;
                        trxBAPSAdjustAmount.ApprovedBy = _user.UserId;
                        trxBAPSAdjustAmount.UpdatedDate = DateTime.Now;
                        trxBAPSAdjustAmount.UpdatedBy = _user.UserId;

                        await trxRABAPSAdjustAmountService.UpdateAsync(uowAR, trxBAPSAdjustAmount);
                        await uowAR.SaveChangesAsync();
                    }


                    var trxRABAPSValidation = await trxRABAPSValidationService
                            .GetListAsIQueryable(uowAR)
                            .Where(x => x.ID == trxBAPSAdjustAmount.trxRABAPSValidationID)
                            .FirstOrDefaultAsync();

                    if (trxRABAPSValidation != null)
                    {
                        //trxRABAPSValidation.mstARActivityStatusID = 5; // Submited BAPS Validation
                        trxRABAPSValidation.UpdatedDate = DateTime.Now;
                        trxRABAPSValidation.UpdatedBy = _user.UserId;

                        await trxRABAPSValidationService.UpdateAsync(uowAR, trxRABAPSValidation);
                        await uowAR.SaveChangesAsync();
                    }

                    var trxRAFirstInvoice = await trxRAFirstInvoiceService.GetListAsIQueryable(uowAR)
                            .Where(x => x.ID == trxBAPSAdjustAmount.trxRABAPSValidationID)
                            .FirstOrDefaultAsync();

                    if (trxRAFirstInvoice != null)
                    {
                        trxRAFirstInvoice.TotalAmount = trxBAPSAdjustAmount.CustomTotalAmount;
                        trxRAFirstInvoice.UpdatedDate = DateTime.Now;
                        trxRAFirstInvoice.UpdatedBy = _user.UserId;

                        await trxRAFirstInvoiceService.UpdateAsync(uowAR, trxRAFirstInvoice);
                        await uowAR.SaveChangesAsync();
                    }

                    

                    var existingTrxARSONumberGroup = await trxARSONumberGroupService.GetByPKAsync(trxRABAPSValidation.trxARSONumberGroupID);

                    if (existingTrxARSONumberGroup != null)
                    {
                        existingTrxARSONumberGroup.mstARActivityStatusID = 5; // Submited BAPS Validation
                        existingTrxARSONumberGroup.UpdatedBy = _user.UserId;
                        existingTrxARSONumberGroup.UpdatedDate = DateTime.Now;
                    };

                    await trxARSONumberGroupService.UpdateAsync(uowAR, existingTrxARSONumberGroup);
                    await uowAR.SaveChangesAsync();

                    var logARActivity = await logARActivityService.GetListAsIQueryable(uowAR)
                            .Where(x => x.SONumber == existingTrxARSONumberGroup.SONumber).FirstOrDefaultAsync();

                    var logARActivityHistory = new logARActivityHistory
                    {
                        logARActivityID = logARActivity.ID,
                        trxARSONumberGroupID = existingTrxARSONumberGroup.ID,
                        mstARActivityStatusID = 5, // Submited BAPS Validation
                        Remark = "Approve Amount Approval",
                        CreatedBy = _user.UserId,
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    };

                    await logARActivityHistoryService.AddAsync(uowAR, logARActivityHistory);
                    await uowAR.SaveChangesAsync();

                }

                await uowAR.CommitAsync();
                return true;
            }
            catch(Exception ex)
            {
                await uowAR.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> Reject(vmListApprovalIds request)
        {
            if (request == null || request.Ids == null || !request.Ids.Any())
                throw new ArgumentException("No IDs provided.");

            var uowAR = unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
            var trxRABAPSAdjustAmountService = serviceProvider.GetRequiredService<ItrxRABAPSAdjustAmountService>();
            var trxRABAPSValidationService = serviceProvider.GetRequiredService<ItrxRABAPSValidationService>();
            var trxRAFirstInvoiceService = serviceProvider.GetRequiredService<ItrxRAFirstInvoiceService>();
            var trxARSONumberGroupService = serviceProvider.GetRequiredService<ItrxARSONumberGroupService>();
            var logARActivityService = serviceProvider.GetRequiredService<IlogARActivityService>();
            var logARActivityHistoryService = serviceProvider.GetRequiredService<IlogARActivityHistoryService>();

            await uowAR.BeginTransactionAsync();
            try
            {
                foreach (var Id in request.Ids)
                {
                    var trxBAPSAdjustAmount = await trxRABAPSAdjustAmountService.GetByPKAsync(Id);
                    if (trxBAPSAdjustAmount != null)
                    {
                        trxBAPSAdjustAmount.IsActive = false;
                        trxBAPSAdjustAmount.ApprovedDate = DateTime.Now;
                        trxBAPSAdjustAmount.ApprovedBy = _user.UserId;
                        trxBAPSAdjustAmount.UpdatedDate = DateTime.Now;
                        trxBAPSAdjustAmount.UpdatedBy = _user.UserId;

                        await trxRABAPSAdjustAmountService.UpdateAsync(uowAR,trxBAPSAdjustAmount);
                        await uowAR.SaveChangesAsync();
                    }

                    var trxRABAPSValidation = await trxRABAPSValidationService
                            .GetListAsIQueryable(uowAR)
                            .Where(x => x.ID == trxBAPSAdjustAmount.trxRABAPSValidationID)
                            .FirstOrDefaultAsync();

                    if (trxRABAPSValidation != null)
                    {
                        //trxRABAPSValidation.mstARActivityStatusID = 6; // Rejected Amount Approval
                        trxRABAPSValidation.UpdatedDate = DateTime.Now;
                        trxRABAPSValidation.UpdatedBy = _user.UserId;

                        await trxRABAPSValidationService.UpdateAsync(uowAR, trxRABAPSValidation);
                        await uowAR.SaveChangesAsync();
                    }

                    var trxRAFirstInvoice = await trxRAFirstInvoiceService.GetListAsIQueryable(uowAR)
                            .Where(x => x.ID == trxBAPSAdjustAmount.trxRABAPSValidationID)
                            .FirstOrDefaultAsync();

                    if (trxRAFirstInvoice != null)
                    {
                        trxRAFirstInvoice.TotalAmount = trxBAPSAdjustAmount.CustomTotalAmount;
                        trxRAFirstInvoice.UpdatedDate = DateTime.Now;
                        trxRAFirstInvoice.UpdatedBy = _user.UserId;

                        await trxRAFirstInvoiceService.UpdateAsync(uowAR, trxRAFirstInvoice);
                        await uowAR.SaveChangesAsync();
                    }


                    var existingTrxARSONumberGroup = await trxARSONumberGroupService.GetByPKAsync(trxRABAPSValidation.trxARSONumberGroupID);

                    var trxARSONumberGroup = new trxARSONumberGroup
                    {
                        mstARActivityStatusID = 6, // Rejected Amount Approval
                        UpdatedBy = _user.UserId,
                        UpdatedDate = DateTime.Now,
                    };

                    await trxARSONumberGroupService.UpdateAsync(uowAR, trxARSONumberGroup);
                    await uowAR.SaveChangesAsync();

                    var logARActivity = await logARActivityService.GetListAsIQueryable(uowAR)
                            .Where(x => x.SONumber == trxARSONumberGroup.SONumber).FirstOrDefaultAsync();

                    var logARActivityHistory = new logARActivityHistory
                    {
                        logARActivityID = logARActivity.ID,
                        trxARSONumberGroupID = trxARSONumberGroup.ID,
                        mstARActivityStatusID = 6, // Rejected Amount Approval
                        Remark = "Rejected Amount Approval",
                        CreatedBy = _user.UserId,
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    };

                    await logARActivityHistoryService.AddAsync(uowAR, logARActivityHistory);
                    await uowAR.SaveChangesAsync();

                }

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
