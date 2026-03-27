using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.HTBGDBS03;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.EmailHelper;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.Email;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using Task = System.Threading.Tasks.Task;

namespace ARSystem.Application.Services.Modules.FIN.StopAccrue
{
    public class StopAccrueRequestService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IStopAccrueRequestService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public async Task<trxStopAccrue> SubmitRequest(vmStopAccrue data)
        {
            var stopAccrueService = serviceProvider.GetRequiredService<ItrxStopAccrueService>();
            var soNumberUploadedService = serviceProvider.GetRequiredService<ItrxStopAccrueSONumberUploadedService>();
            var criteriaService = serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaService>();
            var criteriaSONumberService = serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaSONumberService>();
            var documentService = serviceProvider.GetRequiredService<ItrxARDocumentService>();
            var logService = serviceProvider.GetRequiredService<IlogStopAccrueApprovalService>();
            var emailViewService = serviceProvider.GetRequiredService<IvwStopAccrueEmailService>();

            var uow = unitOfWorkFactory.Create();
            var requestData = pMappingRequest(data);

            try
            {
                await uow.BeginTransactionAsync().ConfigureAwait(false);
                await stopAccrueService.AddAsync(uow, requestData).ConfigureAwait(false);
                await uow.SaveChangesAsync().ConfigureAwait(false);

                foreach (var item in data.UploadedSONumber)
                {
                    item.TrxStopAccrueID = requestData.ID;
                }
                await soNumberUploadedService.BulkInsertOrUpdateAsync(uow, data.UploadedSONumber, new[] { "TrxStopAccrueID", "SONumber" }).ConfigureAwait(false);

                data.ID = requestData.ID;
                requestData.RequestNumber = await pGenerateRequestNumber(uow, requestData).ConfigureAwait(false);
                await stopAccrueService.UpdateAsync(uow, requestData).ConfigureAwait(false);

                if (data.CriteriaList.Any())
                {
                    var criteriaData = pMappingCriteria(data);
                    await criteriaService.AddBulkAsync(uow, criteriaData).ConfigureAwait(false);
                    await uow.SaveChangesAsync().ConfigureAwait(false);

                    var allCriteriaSONumberList = new List<trxStopAccrueCriteriaSONumber>();
                    var allDocuments = new List<trxARDocument>();

                    var savedFiles = new Dictionary<string, (string FilePath, string SavedFileName)>();

                    for (int i = 0; i < data.CriteriaList.Count; i++)
                    {
                        data.CriteriaList[i].ID = criteriaData[i].ID;

                        var criteriaSonumberList = pMappingSONumber(data.CriteriaList[i], data.ID);
                        if (criteriaSonumberList.Any())
                        {
                            allCriteriaSONumberList.AddRange(criteriaSonumberList);
                        }

                        if (data.CriteriaList[i].Attachment != null)
                        {
                            var file = data.CriteriaList[i].Attachment;
                            string originalFileName = file.FileName;
                            string relativePath;
                            string savedFileName;

                            if (savedFiles.ContainsKey(originalFileName))
                            {
                                var existingFile = savedFiles[originalFileName];
                                relativePath = existingFile.FilePath;
                                savedFileName = existingFile.SavedFileName;
                            }
                            else
                            {
                                string folderPath = HostingHelper.GetFolderPathByEnvironment("RAS", "StopAccrue");
                                string fullFilePath = FileHelper.GenerateFilePath(folderPath, originalFileName);

                                await FileHelper.SaveFileAsync(file, fullFilePath);

                                string searchString = Path.DirectorySeparatorChar + "RAS" + Path.DirectorySeparatorChar;
                                int areaIndex = fullFilePath.IndexOf(searchString, StringComparison.OrdinalIgnoreCase);
                                relativePath = fullFilePath.Substring(areaIndex).Replace("\\", "/");

                                if (!relativePath.StartsWith("/"))
                                {
                                    relativePath = "/" + relativePath;
                                }

                                savedFileName = Path.GetFileName(fullFilePath);
                                savedFiles[originalFileName] = (relativePath, savedFileName);
                            }

                            allDocuments.Add(new trxARDocument
                            {
                                trxID = data.CriteriaList[i].ID.ToString(),
                                Modul = "Stop Accrue",
                                OriginalFileName = originalFileName,
                                FileName = savedFileName,
                                FilePath = relativePath
                            });
                        }
                    }

                    if (allCriteriaSONumberList.Any())
                    {
                        await criteriaSONumberService.AddBulkAsync(uow, allCriteriaSONumberList).ConfigureAwait(false);
                    }

                    if (allDocuments.Any())
                    {
                        await documentService.AddBulkAsync(uow, allDocuments).ConfigureAwait(false);
                    }

                    await logService.AddAsync(uow, pMappingLog(requestData, data)).ConfigureAwait(false);
                    await uow.SaveChangesAsync().ConfigureAwait(false);
                }

                if (requestData.StatusID == 2)
                {
                    await pSendApprovalTask(uow, requestData).ConfigureAwait(false);
                    await uow.CommitAsync().ConfigureAwait(false);

                    var sonumbers = data.CriteriaList
                    .SelectMany(c => c.SONumberList)
                    .Select(s => s.SONumber)
                    .ToList();

                    var vwStopAccrueEmail = (await emailViewService
                        .GetListAsync(f => sonumbers.Contains(f.SONumber) && f.RequestNumber == requestData.RequestNumber))
                        .ToList();

                    await pEmailAsync(vwStopAccrueEmail, requestData.ActivityOwner);
                }
                else
                {
                    await uow.CommitAsync().ConfigureAwait(false);
                }

                return requestData;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw;
            }
        }
        public async Task<trxStopAccrue> UpdateRequest(vmStopAccrue data)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var CriteriaService = serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaService>();
                var trxARDocumentService = serviceProvider.GetRequiredService<ItrxARDocumentService>();
                var existingRequest = await serviceProvider.GetRequiredService<ItrxStopAccrueService>().GetByPKAsync(uow, data.ID).ConfigureAwait(false);

                var SONumberUploaded = data.UploadedSONumber;
                foreach (var item in SONumberUploaded)
                {
                    item.TrxStopAccrueID = existingRequest.ID;
                }
                await serviceProvider.GetRequiredService<ItrxStopAccrueSONumberUploadedService>().BulkInsertOrUpdateAsync(uow, SONumberUploaded, new[] { "TrxStopAccrueID", "SONumber" }).ConfigureAwait(false);

                var latestApproval = await serviceProvider.GetRequiredService<IlogStopAccrueApprovalService>().GetListAsync(filter: f => f.TrxStopAccrueID == existingRequest.ID, orderBy: o => o.OrderByDescending(o => o.CreatedDate)).ConfigureAwait(false);
                existingRequest.ActivityOwner = latestApproval.Select(x => x.CreatedBy).FirstOrDefault();

                var existingCriteria = await CriteriaService.GetListAsync(filter: f => f.TrxStopAccrueID == data.ID && f.IsActive == true).ConfigureAwait(false);
                var existingCriteriaList = existingCriteria.ToList();

                var updatedData = pMappingUpdateRequest(existingRequest, data);

                var remainingCriteriaIDs = data.CriteriaList
                                                            .Where(c => c.ID > 0 && c.Attachment == null)
                                                            .Select(c => c.ID)
                                                            .ToList();

                var replacedCriteriaIDs = data.CriteriaList
                    .Where(c => c.ID > 0 && c.Attachment != null)
                    .Select(c => c.ID)
                    .ToList();

                var criteriaToDeactivate = existingCriteriaList
                    .Where(ec => !remainingCriteriaIDs.Contains(ec.ID) || replacedCriteriaIDs.Contains(ec.ID))
                    .ToList();

                var arDocumentToUpdate = new List<trxARDocument>();
                foreach (var criteria in criteriaToDeactivate)
                {
                    criteria.IsActive = false;

                    var existingFiles = await serviceProvider.GetRequiredService<ItrxARDocumentService>()
                        .GetListAsync(f => f.trxID == criteria.ID.ToString() && f.Modul == "Stop Accrue" && f.IsActive == true);

                    foreach (var file in existingFiles)
                    {
                        file.IsActive = false;
                        arDocumentToUpdate.Add(file);

                        if (!string.IsNullOrEmpty(file.FilePath))
                            await FileHelper.DeleteFileAsync(file.FilePath);
                    }

                    var oldSONumbers = await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaSONumberService>()
                        .GetListAsync(uow, filter: f => f.TrxStopAccrueCriteriaID == criteria.ID && f.IsActive == true)
                        .ConfigureAwait(false);

                    if (oldSONumbers.Any())
                    {
                        var oldSONumbersList = oldSONumbers.ToList();
                        foreach (var oldSO in oldSONumbersList)
                        {
                            oldSO.IsActive = false;
                        }

                        await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaSONumberService>()
                            .UpdateBulkAsync(uow, oldSONumbersList)
                            .ConfigureAwait(false);
                    }
                }

                if (criteriaToDeactivate.Any())
                {
                    await CriteriaService.UpdateBulkAsync(uow, criteriaToDeactivate).ConfigureAwait(false);
                }

                if (arDocumentToUpdate.Any())
                {
                    await trxARDocumentService.UpdateBulkAsync(uow, arDocumentToUpdate).ConfigureAwait(false);
                }

                var newCriteriaVMList = data.CriteriaList
                    .Where(c => c.ID <= 0 || (c.ID > 0 && c.Attachment != null))
                    .ToList();

                var newCriteriaList = pMappingNewCriteria(new vmStopAccrue
                {
                    ID = data.ID,
                    CriteriaList = newCriteriaVMList
                });

                if (newCriteriaList.Any())
                {
                    await CriteriaService.AddBulkAsync(uow, newCriteriaList).ConfigureAwait(false);

                    for (int i = 0; i < newCriteriaVMList.Count; i++)
                    {
                        var criteriaVM = newCriteriaVMList[i];
                        var newCriteria = newCriteriaList[i];

                        if (criteriaVM.Attachment != null)
                        {
                            string folderPath = HostingHelper.GetFolderPathByEnvironment("RAS", "StopAccrue");
                            var file = criteriaVM.Attachment;

                            string fullFilePath = FileHelper.GenerateFilePath(folderPath, file.FileName);
                            await FileHelper.SaveFileAsync(file, fullFilePath);

                            string searchString = Path.DirectorySeparatorChar + "RAS" + Path.DirectorySeparatorChar;
                            int areaIndex = fullFilePath.IndexOf(searchString, StringComparison.OrdinalIgnoreCase);
                            string relativePath = fullFilePath.Substring(areaIndex).Replace("\\", "/");

                            if (!relativePath.StartsWith("/"))
                                relativePath = "/" + relativePath;

                            var document = new trxARDocument()
                            {
                                trxID = newCriteria.ID.ToString(),
                                Modul = "Stop Accrue",
                                OriginalFileName = file.FileName,
                                FileName = Path.GetFileName(fullFilePath),
                                FilePath = relativePath
                            };

                            await serviceProvider.GetRequiredService<ItrxARDocumentService>().AddAsync(uow, document).ConfigureAwait(false);
                        }

                        var newSONumbers = criteriaVM.SONumberList ?? new List<trxStopAccrueCriteriaSONumber>();
                        var soNumbersToInsert = new List<trxStopAccrueCriteriaSONumber>();

                        foreach (var soNumber in newSONumbers)
                        {
                            var newSONumber = new trxStopAccrueCriteriaSONumber
                            {
                                TrxStopAccrueID = data.ID,
                                TrxStopAccrueCriteriaID = newCriteria.ID,
                                SONumber = soNumber.SONumber,
                                RevenueAmount = soNumber.RevenueAmount,
                                AdjustmentRevenue = soNumber.AdjustmentRevenue,
                                CapexAmount = soNumber.CapexAmount,
                                CompensationAmount = soNumber.CompensationAmount,
                                DismantleDate = soNumber.DismantleDate,
                                IsActive = true
                            };

                            soNumbersToInsert.Add(newSONumber);
                        }

                        if (soNumbersToInsert.Any())
                        {
                            await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaSONumberService>()
                                .BulkInsertOrUpdateAsync(uow, soNumbersToInsert)
                                .ConfigureAwait(false);
                        }
                    }
                }

                var remainingCriteriaVMList = data.CriteriaList
                    .Where(c => c.ID > 0 && c.Attachment == null)
                    .ToList();

                foreach (var criteriaVM in remainingCriteriaVMList)
                {
                    var oldSONumbers = await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaSONumberService>()
                        .GetListAsync(uow, filter: f => f.TrxStopAccrueCriteriaID == criteriaVM.ID && f.IsActive == true)
                        .ConfigureAwait(false);

                    if (oldSONumbers.Any())
                    {
                        var oldSONumbersList = oldSONumbers.ToList();
                        foreach (var oldSO in oldSONumbersList)
                        {
                            oldSO.IsActive = false;
                        }

                        await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaSONumberService>()
                            .UpdateBulkAsync(uow, oldSONumbersList)
                            .ConfigureAwait(false);
                    }

                    var newSONumbers = criteriaVM.SONumberList ?? new List<trxStopAccrueCriteriaSONumber>();
                    var soNumbersToInsert = new List<trxStopAccrueCriteriaSONumber>();

                    foreach (var soNumber in newSONumbers)
                    {
                        var newSONumber = new trxStopAccrueCriteriaSONumber
                        {
                            TrxStopAccrueID = data.ID,
                            TrxStopAccrueCriteriaID = criteriaVM.ID,
                            SONumber = soNumber.SONumber,
                            RevenueAmount = soNumber.RevenueAmount,
                            AdjustmentRevenue = soNumber.AdjustmentRevenue,
                            CapexAmount = soNumber.CapexAmount,
                            CompensationAmount = soNumber.CompensationAmount,
                            DismantleDate = soNumber.DismantleDate,
                            IsActive = true
                        };

                        soNumbersToInsert.Add(newSONumber);
                    }

                    if (soNumbersToInsert.Any())
                    {
                        await serviceProvider.GetRequiredService<ItrxStopAccrueCriteriaSONumberService>()
                            .BulkInsertOrUpdateAsync(uow, soNumbersToInsert)
                            .ConfigureAwait(false);
                    }
                }

                await serviceProvider.GetRequiredService<ItrxStopAccrueService>().UpdateAsync(uow, updatedData).ConfigureAwait(false);
                await serviceProvider.GetRequiredService<IlogStopAccrueApprovalService>().AddAsync(uow, pMappingUpdateLog(updatedData, data)).ConfigureAwait(false);

                if (updatedData.StatusID == 2)
                {
                    await pSendApprovalTask(uow, updatedData).ConfigureAwait(false);
                    await uow.CommitAsync().ConfigureAwait(false);

                    var sonumbers = data.CriteriaList
                        .SelectMany(c => c.SONumberList)
                        .Select(s => s.SONumber)
                        .ToList();

                    var vwStopAccrueEmail = (await serviceProvider.GetRequiredService<IvwStopAccrueEmailService>()
                        .GetListAsync(f => sonumbers.Contains(f.SONumber) && f.RequestNumber == updatedData.RequestNumber))
                        .ToList();

                    await pEmailAsync(vwStopAccrueEmail, updatedData.ActivityOwner);
                }
                else if (updatedData.StatusID == 12)
                {
                    await uow.CommitAsync().ConfigureAwait(false);

                    var sonumbers = data.CriteriaList
                        .SelectMany(c => c.SONumberList)
                        .Select(s => s.SONumber)
                        .ToList();

                    var vwStopAccrueEmail = (await serviceProvider.GetRequiredService<IvwStopAccrueEmailService>()
                        .GetListAsync(f => sonumbers.Contains(f.SONumber) && f.RequestNumber == updatedData.RequestNumber))
                        .ToList();

                    await pEmailAsync(vwStopAccrueEmail, updatedData.ActivityOwner);
                }
                else
                {
                    await uow.CommitAsync().ConfigureAwait(false);
                }

                return updatedData;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw ex;
            }
        }
        public async Task<bool> ClearDraft(long trxStopAccrueID)
        {

            return true;
        }

        #region Helper
        private async Task<string> pGenerateRequestNumber(IUnitOfWork uow, trxStopAccrue headerData)
        {
            string num = headerData.ID.ToString().PadLeft(4, '0');
            var type = await serviceProvider.GetRequiredService<ImstStopAccrueSubmissionTypeService>().GetByPKAsync(uow, headerData.SubmissionTypeID!).ConfigureAwait(false);
            var department = await serviceProvider.GetRequiredService<ImstDepartmentService>().GetListAsync(uow, filter: f => f.DepartmentCode == _user.DepartmentCode).ConfigureAwait(false);
            var departmentInitial = department.Any() ? department.First().DepartmentInitial : "-";
            return $"{num}/{type.TypeCode}/{departmentInitial}/{pMonthRomawi(DateTime.Now.Month)}/{DateTime.Now.Year}/N";
        }
        private trxStopAccrue pMappingRequest(vmStopAccrue data)
        {
            var statusId = data.Action == "submit" ? 2 : 1;
            var actOwner = data.Action == "submit" ? _user.Superior : _user.UserId;
            return new trxStopAccrue()
            {
                RequestNumber = data.RequestNumber,
                StatusID = statusId,
                SubmissionTypeID = data.SubmissionTypeID,
                StartEffectiveDate = data.StartEffectiveDate,
                EndEffectiveDate = data.EndEffectiveDate,
                DeptCode = _user.DepartmentCode,
                DirectorateCode = _user.DirectorateCode,
                RequestRemarks = data.RequestRemarks,
                TenantTypeCategory = data.TenantTypeCategory,
                ActivityOwner = actOwner
            };
        }
        private List<trxStopAccrueCriteria> pMappingCriteria(vmStopAccrue data)
        {
            return data.CriteriaList.Select(x => new trxStopAccrueCriteria()
            {
                TrxStopAccrueID = data.ID.Value,
                MstStopAccrueCategoryCaseID = x.MstStopAccrueCategoryCaseID,
                MstStopAccrueDetailCaseID = x.MstStopAccrueDetailCaseID,
                EffectiveDate = x.EffectiveDate,
                Remarks = x.Remarks,
                RiskMitigation = x.RiskMitigation,
                ActivityPlan = x.ActivityPlan,
                StartEffectiveDate = x.StartEffectiveDate,
                EndEffectiveDate = x.EndEffectiveDate,
                IsChange = x.IsChange
            }).ToList();
        }
        private List<trxStopAccrueCriteria> pMappingNewCriteria(vmStopAccrue data)
        {
            var newCriteriaFromRequest = data.CriteriaList.Where(c => c.ID <= 0).ToList();
            return newCriteriaFromRequest.Select(x => new trxStopAccrueCriteria()
            {
                TrxStopAccrueID = data.ID.Value,
                MstStopAccrueCategoryCaseID = x.MstStopAccrueCategoryCaseID,
                MstStopAccrueDetailCaseID = x.MstStopAccrueDetailCaseID,
                EffectiveDate = x.EffectiveDate,
                Remarks = x.Remarks,
                RiskMitigation = x.RiskMitigation,
                ActivityPlan = x.ActivityPlan,
                StartEffectiveDate = x.StartEffectiveDate,
                EndEffectiveDate = x.EndEffectiveDate,
                IsChange = x.IsChange
            }).ToList();
        }
        private List<trxStopAccrueCriteriaSONumber> pMappingSONumber(vmStopAccrueCriteria data, int? trxStopAccrueID)
        {
            if (data.SONumberList.Any())
            {
                return data.SONumberList.Select(x => new trxStopAccrueCriteriaSONumber()
                {
                    TrxStopAccrueCriteriaID = data.ID,
                    TrxStopAccrueID = trxStopAccrueID,
                    SONumber = x.SONumber,
                    RevenueAmount = x.RevenueAmount,
                    AdjustmentRevenue = x.AdjustmentRevenue,
                    CapexAmount = x.CapexAmount,
                    CompensationAmount = x.CompensationAmount,
                    DismantleDate = x.DismantleDate,
                    MstCompanyID = x.MstCompanyID,
                }).ToList();
            }
            else
            {
                return new List<trxStopAccrueCriteriaSONumber>();
            }
        }
        private trxStopAccrue pMappingUpdateRequest(trxStopAccrue existingData, vmStopAccrue data)
        {
            var statusId = data.Action == "submit" ? 2 : 1;

            if (data.Action == "submit")
            {
                statusId = existingData.StatusID == 9 ? 8 : existingData.StatusID == 13 ? 12 : statusId;
            }
            else if (data.Action == "draft")
            {
                statusId = 1;
            }
            else
            {
                statusId = existingData.StatusID;
            }

            var actOwner = existingData.ActivityOwner;
            if (statusId == 2)
            {
                actOwner = data.Action == "submit" ? _user.Superior : existingData.ActivityOwner;
            }
            existingData.StatusID = statusId;
            existingData.RequestNumber = existingData.RequestNumber;
            existingData.StartEffectiveDate = data.StartEffectiveDate;
            existingData.EndEffectiveDate = data.EndEffectiveDate;
            existingData.DeptCode = _user.DepartmentCode;
            existingData.SubmissionTypeID = data.SubmissionTypeID;
            existingData.DirectorateCode = _user.DirectorateCode;
            existingData.RequestRemarks = data.RequestRemarks;
            existingData.TenantTypeCategory = data.TenantTypeCategory;
            existingData.ActivityOwner = actOwner;
            return existingData;
        }
        private logStopAccrueApproval pMappingLog(trxStopAccrue request, vmStopAccrue data)
        {
            return new logStopAccrueApproval()
            {
                TrxStopAccrueID = request.ID,
                mstStopAccrueStatusID = request.StatusID,
                Decision = "Request",
                ApprovalRemarks = request.RequestRemarks,
                MstCompanyGroupID = request.MstCompanyGroupID,
                MstCompanyID = request.MstCompanyID,
            };
        }
        private logStopAccrueApproval pMappingUpdateLog(trxStopAccrue request, vmStopAccrue data)
        {
            return new logStopAccrueApproval()
            {
                TrxStopAccrueID = request.ID,
                mstStopAccrueStatusID = data.StatusID.Value,
                Decision = "Revision",
                ApprovalRemarks = data.RequestRemarks,
                MstCompanyGroupID = request.MstCompanyGroupID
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
        private async Task pSendApprovalTask(IUnitOfWork uow, trxStopAccrue data)
        {
            var superioData = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => f.Employ_Id == _user.Superior).ConfigureAwait(false);
            data.StatusID = superioData.First().LevelPositionID.Trim() == "2" ? 6 : 3;
            await serviceProvider.GetRequiredService<ItrxStopAccrueService>().UpdateAsync(uow, data).ConfigureAwait(false);
        }
        private async Task pEmailAsync(List<vwStopAccrueEmail> data, string ActivityOwner)
        {
            var emp = await serviceProvider.GetRequiredService<IMF_EMPLOYEEService>().GetListAsync(filter: f => f.Employ_Id == ActivityOwner).ConfigureAwait(false);

            string emailTo = emp.Select(x => x.Email).FirstOrDefault();
            string emailCc = "revenue-earning.asset@tower-bersama.com";
            string emailBcc = "";
            string Subject = "";
            string email = "";
            string Header = "";
            string Body = "";
            string Footer = "";

            var urlBuilder = serviceProvider.GetRequiredService<IUrlBuilder>();
            string linkUrl = urlBuilder.BuildAbsoluteUrl("/Accounting/RAS/StopAccrue/Approval");

            Subject = $"{string.Join(", ", data.Select(x => x.SubmissionType).FirstOrDefault()) + " Accrue"} - " +
                      $"{string.Join(", ", data.Select(x => x.Status).FirstOrDefault())} - " +
                      $"{string.Join(", ", data.Select(x => x.RequestNumber).FirstOrDefault())}";

            Header = "<p>Dengan Hormat,</p>" +
                        "<p>Mohon Approval nya untuk site berikut ini :</p>" +
                        $"<table>" +
                        $"	<tr><td>No Form <td>: {string.Join(", ", data.Select(x => x.RequestNumber).FirstOrDefault())}</td></td></tr>" +
                        $"	<tr><td>Type Pengajuan <td>: {string.Join(", ", data.Select(x => x.SubmissionType).FirstOrDefault()) + " Accrue"}</td></td></tr>" +
                        $"	<tr><td>Status Pengajuan <td>: {string.Join(", ", data.Select(x => x.Status).FirstOrDefault())}</td></td></tr>" +
                        $"	<tr><td>Remark <td>: {string.Join(", ", data.Select(x => x.ApprovalRemarks).FirstOrDefault())}</td></td></tr>" +
                        $"	<tr><td>Site <td>: </td></td></tr>" +
                        $"</table>";

            Body = "<table border='1' cellpadding='5' cellspacing='0' style='border-collapse: collapse; width: 100%;'>" +
                        "<thead style='background-color: #f2f2f2; font-weight: bold;'>" +
                            "<tr>" +
                                "<th>SO Number</th>" +
                                "<th>Site ID</th>" +
                                "<th>Site Name</th>" +
                                "<th>Operator Name</th>" +
                                "<th>Effective Date</th>" +
                            "</tr>" +
                        "</thead>" +
                        "<tbody>";

            foreach (var x in data)
            {
                Body += "<tr>";
                Body += $"<td>{x.SONumber ?? "-"}</td>";
                Body += $"<td>{x.SiteID ?? "-"}</td>";
                Body += $"<td>{x.SiteName ?? "-"}</td>";
                Body += $"<td>{x.OperatorID ?? "-"}</td>";
                Body += $"<td>{x.EffectiveDate:dd MMM yyyy}</td>";
                Body += "</tr>";
            }

            Body += "</tbody></table>";

            Footer = "<p>Permintaan dapat di access di menu berikut:<br>" +
                        $"<a href='{linkUrl}'>Link URL Aplikasi Stop Accrue</a></p>" +
                        "<p>Demikian informasi ini kami sampaikan.<br>Terima kasih.</p>" +
                        "<table style='border-style:none;font-family:arial;font-size:14px;'>" +
                            "<tr style='text-decoration: underline; font-weight:bold;'>" +
                                "<td align='left'>AR System Notification</td>" +
                            "</tr>" +
                            "<tr style='font-size:12px; font-style:italic;'>" +
                                "<td align ='left'>*This is an automatic e-mail, please do not reply.</td>" +
                            "</tr>" +
                        "</table>";

            email = Header + Body + Footer;

            var _to = new List<string>(emailTo.Split(';'));
            var _cc = new List<string>(emailCc.Split(';'));
            var _bcc = new List<string>(emailBcc.Split(';'));
            var _attachment = new List<string>();

            var message = new vmEmailSender()
            {
                ApplicationID = 3,
                Module = "Stop Accrue",
                Subject = Subject,
                TemplateCode = null,
                To = _to,
                CC = _cc,
                BCC = _bcc,
                Attachment = _attachment,
                HTMLBody = email
            };

            await serviceProvider.GetRequiredService<IEmailService>()
                                 .Send(_user.UserId, message);
        }
        #endregion

    }
}
