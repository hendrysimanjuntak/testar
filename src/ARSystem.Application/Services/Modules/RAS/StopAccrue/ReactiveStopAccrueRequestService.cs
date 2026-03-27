using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using ARSystem.Infrastructure.Data;
using Azure.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.StopAccrue
{
    public class ReactiveStopAccrueRequestService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider) : IReactiveStopAccrueRequestService
    {
        public async Task<trxReactiveAccrue> SubmitRequest(vmReactiveStopAccrue data)
        {
            var uow = unitOfWorkFactory.Create();
            var requestData = pMappingRequest(data);
            try
            {
                await uow.BeginTransactionAsync();
                await serviceProvider.GetRequiredService<ItrxReactiveAccrueService>().AddAsync(uow, requestData);
                await uow.SaveChangesAsync();
                requestData.RequestNumber = await pGenerateRequestNumber(requestData);
                Task taskUpdate = serviceProvider.GetRequiredService<ItrxReactiveAccrueService>().UpdateAsync(uow, requestData);
                await uow.SaveChangesAsync();
                Task taskLog = serviceProvider.GetRequiredService<IlogReactiveStopAccrueActivityService>().AddAsync(uow, pMappingLog(requestData, data));
                await uow.CommitAsync();
                return requestData;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }

        //public async Task<trxReactiveAccrue> UpdateRequest(vmReactiveStopAccrue data)
        //{
        //    var uow = unitOfWorkFactory.Create();
        //    var CriteriaService = serviceProvider.GetRequiredService<ItrxReactiveAccrueService>();

        //    var existingRequest = await serviceProvider.GetRequiredService<ItrxReactiveAccrueService>().GetByPKAsync(data.ID);
        //    var updatedData = pMappingUpdateRequest(existingRequest, data);
        //    var existingCriteria = await CriteriaService.GetListAsync(filter: f => f.TrxStopAccrueID == updatedData.ID);
        //    var updatedCriteria = pMappingUpdateCriteria(existingCriteria.ToList(), data.CriteriaList);
        //    var TaskCollection = new List<Task>();
        //    foreach (var criteriaList in data.CriteriaList)
        //    {
        //        // Ambil data existing dari database berdasarkan Criteria ID
        //        var existingSONumbers = await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaSONumberService>().GetListAsync(filter: f => f.TrxStopAccrueCriteriaID == criteriaList.ID && f.IsActive == true);

        //        // Mapping untuk mempermudah pencocokan SONumber
        //        var newSONumbers = criteriaList.SONumberList ?? new List<trxStopAccrueCriteriaSONumber>();

        //        // Update dan Tambah
        //        foreach (var newSONumber in newSONumbers)
        //        {
        //            var existing = existingSONumbers.FirstOrDefault(x => x.SONumber == newSONumber.SONumber);

        //            if (existing != null)
        //            {
        //                // Update existing
        //                existing.AccrueRevenue = newSONumber.AccrueRevenue;
        //                existing.AdjustmentRevenue = newSONumber.AdjustmentRevenue;
        //                existing.CapexAmount = newSONumber.CapexAmount;
        //                existing.CompensationAmount = newSONumber.CompensationAmount;
        //                existing.MstCompanyID = newSONumber.MstCompanyID;
        //            }
        //            else
        //            {
        //                // Tambah baru
        //                var newEntry = new trxStopAccrueCriteriaSONumber
        //                {
        //                    TrxStopAccrueCriteriaID = criteriaList.ID,
        //                    SONumber = newSONumber.SONumber,
        //                    AccrueRevenue = newSONumber.AccrueRevenue,
        //                    AdjustmentRevenue = newSONumber.AdjustmentRevenue,
        //                    CapexAmount = newSONumber.CapexAmount,
        //                    CompensationAmount = newSONumber.CompensationAmount,
        //                    MstCompanyID = newSONumber.MstCompanyID,
        //                };

        //                existingSONumbers.Append(newEntry);
        //            }
        //        }

        //        // Hapus data yang tidak ada di list baru
        //        foreach (var existing in existingSONumbers)
        //        {
        //            bool stillExists = newSONumbers.Any(x => x.SONumber == existing.SONumber);
        //            if (!stillExists)
        //            {
        //                // Soft delete (IsActive = false) atau delete langsung
        //                existing.IsActive = false;
        //            }
        //        }
        //        TaskCollection.Add(serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaSONumberService>().UpdateBulkAsync(uow, existingSONumbers));
        //    }

        //    Task taskUpdateRequest = serviceProvider.GetRequiredService<ItrxStopAccrueService>().UpdateAsync(uow, updatedData);
        //    Task taskLog = serviceProvider.GetRequiredService<IlogStopAccrueActivityService>().AddAsync(uow, pMappingLog(updatedData, data));
        //    TaskCollection.Insert(0,taskUpdateRequest);
        //    TaskCollection.Add(taskLog);
        //    await Task.WhenAll(TaskCollection);
        //    await uow.CommitAsync();
        //    return updatedData;
        //}
        //public async Task<bool> ClearDraft(long trxStopAccrueID)
        //{
            
        //    return true;
        //}

        #region Helper
        private async Task<string> pGenerateRequestNumber(trxReactiveAccrue headerData)
        {
            string num = headerData.ID.ToString().PadLeft(4, '0');
            return $"{num}/{pMonthRomawi(DateTime.Now.Month)}/{DateTime.Now.Year}"; //Tanya format ke PM / APM
        }

        private trxReactiveAccrue pMappingRequest(vmReactiveStopAccrue data)
        {
            return new trxReactiveAccrue()
            {
                ID = data.ID,
                RequestNumber = data.RequestNumber,
                //RequestNumber = "Test 01",
                StatusID = data.StatusID,
                StartEffectiveDate = data.StartEffectiveDate,
                EndEffectiveDate = data.EndEffectiveDate,
            };
        }

        //private trxStopAccrue pMappingUpdateRequest(trxStopAccrue existingData, vmStopAccrue data)
        //{
        //    existingData.StatusID = data.StatusID;
        //    existingData.RequestNumber = data.RequestNumber;
        //    existingData.StartEffectiveDate = data.StartEffectiveDate;
        //    existingData.EndEffectiveDate = data.EndEffectiveDate;
        //    existingData.DepartInitial = data.DepartInitial;
        //    existingData.DeptCode = data.DeptCode;
        //    existingData.SubmissionTypeID = data.SubmissionTypeID;
        //    return existingData;
        //}

        //private List<trxStopAccrueCriteria> pMappingUpdateCriteria(List<trxStopAccrueCriteria> existingData, List<vmStopAccrueCriteria> data)
        //{
        //    var updatedList = new List<trxStopAccrueCriteria>();
        //    foreach (var updateItem in data)
        //    {
        //        var exist = existingData.FirstOrDefault(e => e.ID == updateItem.ID);
        //        if (exist != null)
        //        {
        //            exist.MstStopAccrueCategoryCaseID = updateItem.MstStopAccrueCategoryCaseID;
        //            exist.MstStopAccrueDetailCaseID = updateItem.MstStopAccrueDetailCaseID;
        //            updatedList.Add(exist);
        //        }
        //        else
        //        {
        //            var newItem = new trxStopAccrueCriteria()
        //            {
        //                MstStopAccrueCategoryCaseID = updateItem.MstStopAccrueCategoryCaseID,
        //                MstStopAccrueDetailCaseID = updateItem.MstStopAccrueDetailCaseID,
        //            };
        //            updatedList.Add(newItem);
        //        }
        //    }
        //    return updatedList;
        //}
        private logReactiveStopAccrueActivity pMappingLog(trxReactiveAccrue request, vmReactiveStopAccrue data)
        {
            return new logReactiveStopAccrueActivity()
            {
                trxReactiveAccrueID = request.ID,
                StatusID = data.StatusID,
                Activity = "Request",
                Remarks = "",
                CreatedBy = request.CreatedBy,
                CreatedDate = request.CreatedDate,
            };
        }

        private string pMonthRomawi(int month)
        {
            string monthRowami = "";
            switch (month)
            {
                case 1:
                    monthRowami = "I"; break;
                case 2:
                    monthRowami = "II"; break;
                case 3:
                    monthRowami = "III"; break;
                case 4:
                    monthRowami = "IV"; break;
                case 5:
                    monthRowami = "V"; break;
                case 6:
                    monthRowami = "VI"; break;
                case 7:
                    monthRowami = "VII"; break;
                case 8:
                    monthRowami = "VIII"; break;
                case 9:
                    monthRowami = "IX"; break;
                case 10:
                    monthRowami = "X"; break;
                case 11:
                    monthRowami = "XI"; break;
                case 12:
                    monthRowami = "XII"; break;

            }
            return monthRowami;
        }
        #endregion

    }
}
