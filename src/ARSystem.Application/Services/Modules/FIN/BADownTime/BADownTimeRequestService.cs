using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.Dashboard.BADownTime;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.BADownTime;
using ARSystem.Infrastructure.Data;
using Azure.Core;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;

namespace ARSystem.Application.Services.Modules.FIN.StopAccrue
{
    public class BADownTimeRequestService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IBADownTimeRequestService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public async Task<trxBADownTime> Create(vmBADownTime data)
        {
            var uow = unitOfWorkFactory.Create();
            var requestData = pMappingRequest(data);
            try
            {
                await uow.BeginTransactionAsync();
                await serviceProvider.GetRequiredService<ItrxBADownTimeService>().AddAsync(uow, requestData); //Header
                await uow.SaveChangesAsync();

                requestData.RequestNumber = await pGenerateRequestNumber(requestData);
                var update = serviceProvider.GetRequiredService<ItrxBADownTimeService>().UpdateAsync(uow, requestData); //Update Header (Request Number)

                var listDocument = new List<trxARDocument>();
                if (data.Attachment != null)
                {
                    //string basePath = FileHelper.GetBasePath();
                    //string folderPath = Path.Combine(basePath + "\\ARD\\BADownTime");
                    string folderPath = HostingHelper.GetFolderPathByEnvironment("ARD", "BADownTime"); // tambahkan / ARD
                    var file = data.Attachment;

                    string fullFilePath = FileHelper.GenerateFilePath(folderPath, file.FileName);
                    await FileHelper.SaveFileAsync(file, fullFilePath);
                    string searchString = Path.DirectorySeparatorChar + "ARD" + Path.DirectorySeparatorChar;
                    int areaIndex = fullFilePath.IndexOf(searchString, StringComparison.OrdinalIgnoreCase);
                    //Directory.CreateDirectory(folderPath);
                    string relativePath = fullFilePath.Substring(areaIndex).Replace("\\", "/");
                    if (!relativePath.StartsWith("/"))
                        relativePath = "/" + relativePath;

                    var document = new trxARDocument()
                    {
                        trxID = data.ID.ToString(),
                        Modul = "BA DownTime",
                        OriginalFileName = file.FileName,
                        FileName = Path.GetFileName(fullFilePath),
                        FilePath = relativePath
                    };
                    listDocument.Add(document);
                }

                await serviceProvider.GetRequiredService<ItrxARDocumentService>().AddBulkAsync(uow, listDocument).ConfigureAwait(false);
                var taskDetail = serviceProvider.GetRequiredService<ItrxBADownTimeCompanyService>().AddAsync(uow, pMappingDetail(requestData, data, listDocument));
                var taskLog = serviceProvider.GetRequiredService<IlogBADownTimeService>().AddAsync(uow, pMappingLog(requestData, data));

                var taskCollection = new List<Task> {update, taskDetail, taskLog };
                await Task.WhenAll(taskCollection);

                await uow.CommitAsync();

                return requestData;
            }
            catch (Exception ex) 
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }

        //public async Task<trxBADownTimeCompany> Update(trxBADownTimeCompany dataPut)
        //{
        //    var testUsert = _user.UserId;
        //    var uow = unitOfWorkFactory.Create("TBIGSYSDB01_TBGARSystem");
        //    await uow.BeginTransactionAsync();
        //    var masterService = serviceProvider.GetRequiredService<ItrxBADownTimeCompanyService>();
        //    var existingData = await pMappingBAD(uow, dataPut);
        //    await masterService.UpdateAsync(uow, existingData);
        //    await uow.CommitAsync();
        //    return dataPut;
        //}

        
        public async Task<vmBADownTime> Update(vmBADownTime dataPut) 
        {
            var uow = unitOfWorkFactory.Create();
            await uow.BeginTransactionAsync().ConfigureAwait(false);

            var listDocument = new List<trxARDocument>();
            if (dataPut.Attachment != null)
            {
                string folderPath = HostingHelper.GetFolderPathByEnvironment("ARD", "BADownTime"); // tambahkan / ARD
                var file = dataPut.Attachment;

                string fullFilePath = FileHelper.GenerateFilePath(folderPath, file.FileName);
                await FileHelper.SaveFileAsync(file, fullFilePath);
                string searchString = Path.DirectorySeparatorChar + "ARD" + Path.DirectorySeparatorChar;
                int areaIndex = fullFilePath.IndexOf(searchString, StringComparison.OrdinalIgnoreCase);
                string relativePath = fullFilePath.Substring(areaIndex).Replace("\\", "/");
                if (!relativePath.StartsWith("/"))
                    relativePath = "/" + relativePath;

                var updateDocument = new trxARDocument()
                {
                    trxID = dataPut.ID.ToString(),
                    Modul = "BA DownTime",
                    OriginalFileName = file.FileName,
                    FileName = Path.GetFileName(fullFilePath),
                    FilePath = relativePath
                };
                listDocument.Add(updateDocument);
            }

            var masterService = serviceProvider.GetRequiredService<ItrxBADownTimeCompanyService>(); //disini
            var existingData = await pMappingBAD(uow, dataPut, listDocument);

            dataPut.ID = existingData.TrxBADownTimeID;
            var headerService = serviceProvider.GetRequiredService<ItrxBADownTimeService>();
            var headerData = await pUpdateHeader2(uow, dataPut);

            var taskLog = serviceProvider.GetRequiredService<IlogBADownTimeService>().AddAsync(uow, pMappingLogApproval2(dataPut));

            await headerService.UpdateAsync(uow, headerData).ConfigureAwait(false);
            await masterService.UpdateAsync(uow, existingData).ConfigureAwait(false);

            await uow.CommitAsync();
            return dataPut;
        }


        private async Task<trxBADownTime> pUpdateHeader2(IUnitOfWork uow, vmBADownTime? dataPut)
        {
            if (dataPut == null) throw new ArgumentNullException(nameof(dataPut));
            //dataPut.ID = 12124;
            var headerData = await serviceProvider.GetRequiredService<ItrxBADownTimeService>().GetByPKAsync(uow, dataPut.ID);
            headerData.StatusID = 2;
            //if (dataPut.StatusID == 3)
            //{
            //    headerData.ActivityOwner = "";
            //}
            //else
            //{
            //    headerData.ActivityOwner = headerData.CreatedBy;
            //}
            return headerData;
        }

        private async Task<trxBADownTimeCompany> pMappingBAD(IUnitOfWork uow, vmBADownTime dataPut, List <trxARDocument> listDocument)
        {
            var existingData = await serviceProvider.GetRequiredService<ItrxBADownTimeCompanyService>().GetByPKAsync(uow, dataPut.ID);
            existingData.MstCompanyID = dataPut.MstCompanyID;
            existingData.OperatorID = dataPut.OperatorID;
            existingData.PenaltyAmount = dataPut.PenaltyAmount;
            existingData.PenaltyPeriod = dataPut.PenaltyPeriod;
            existingData.Remarks = dataPut.Remarks;
            existingData.Attachment = listDocument.FirstOrDefault()?.FilePath;

            return existingData;
        }

        public async Task<vmApprovalBADT> Approval(vmApprovalBADT dataPut) 
        {
            var trxARDocumentService = serviceProvider.GetRequiredService<ItrxARDocumentService>();
            var uow = unitOfWorkFactory.Create();
            await uow.BeginTransactionAsync().ConfigureAwait(false);
            var headerService = serviceProvider.GetRequiredService<ItrxBADownTimeService>();
            var headerData = await pUpdateHeader(uow, dataPut);

            var masterService = serviceProvider.GetRequiredService<ItrxBADownTimeCompanyService>();
            var existingData = await pUpdateApproval(uow, dataPut);

            var invList = pMappingInvList(dataPut);
            await serviceProvider.GetRequiredService<ItrxInvBADTService>().AddBulkAsync(uow, invList).ConfigureAwait(false);

            var taskLog = serviceProvider.GetRequiredService<IlogBADownTimeService>().AddAsync(uow, pMappingLogApproval(dataPut));


            await headerService.UpdateAsync(uow, headerData).ConfigureAwait(false);
            await masterService.UpdateAsync(uow, existingData).ConfigureAwait(false);
            await uow.CommitAsync().ConfigureAwait(false);
            return dataPut;
        }

        private async Task<trxBADownTime> pUpdateHeader(IUnitOfWork uow, vmApprovalBADT? dataPut)
        {
            if (dataPut == null) throw new ArgumentNullException(nameof(dataPut));
            var headerData = await serviceProvider.GetRequiredService<ItrxBADownTimeService>().GetByPKAsync(uow, dataPut.ID);
            headerData.StatusID = dataPut.StatusID;
            headerData.Remarks = dataPut.Remarks;
            if (dataPut.StatusID == 3)
            {
                headerData.ActivityOwner = "";
            } else
            {
                headerData.ActivityOwner = headerData.CreatedBy;
            }
            return headerData;
        }

        private async Task<trxBADownTimeCompany> pUpdateApproval(IUnitOfWork uow, vmApprovalBADT? dataPut)
        {
            if (dataPut == null) throw new ArgumentNullException(nameof(dataPut));
            var listdata = await serviceProvider.GetRequiredService<ItrxBADownTimeCompanyService>().GetListAsync(uow, filter: f => f.TrxBADownTimeID == dataPut.ID);
            var existingData = listdata.FirstOrDefault();
            if (existingData == null)
                throw new Exception($"Data with TrxBADownTimeID = {dataPut.ID} not found");
            existingData.Remarks = dataPut.RemarksReq;

            return existingData;
        }

        private List<trxBADTInv> pMappingInvList(vmApprovalBADT data)
        {
            if (data.InvNoList == null || !data.InvNoList.Any())
                return new List<trxBADTInv>();

            return data.InvNoList
                .Where(inv => !string.IsNullOrWhiteSpace(inv))
                .Select(inv => new trxBADTInv
                {
                    trxBADownTimeID = data.ID,
                    trxBADownTimeStatusID = data.StatusID,
                    InvNo = inv
                }).ToList();
        }

        private async Task<string> pGenerateRequestNumber(trxBADownTime headerData)
        {
            string num = headerData.ID.ToString().PadLeft(4, '0');
            //await serviceProvider.GetRequiredService<ItrxBADownTimeService>().GetByPKAsync(headerData.ID);
            return $"{pMonthRomawi(DateTime.Now.Month)}/{DateTime.Now.Year}/{num}";
        }

        private trxBADownTime pMappingRequest(vmBADownTime data)
        {
            return new trxBADownTime()
            {
                RequestNumber = data.RequestNumber,
                StatusID = 2,
                Remarks = data.Remarks,
                //ActivityOwner = _user.Superior
                //ActivityOwner = "201403180182 201803020019"
                ActivityOwner = "201403180182 201803020019 201306200056 201008150115"
            };
        }
        private trxBADownTimeCompany pMappingDetail(trxBADownTime request, vmBADownTime data, List<trxARDocument> listDocument)
        {
            return new trxBADownTimeCompany()
            {
                //TrxBADownTimeID = request.ID,
                TrxBADownTimeID = (int)request.ID,
                CompanyID = data.CompanyID,
                OperatorID = data.OperatorID,
                PenaltyAmount = data.PenaltyAmount,
                PenaltyPeriod = data.PenaltyPeriod,
                Remarks  = data.Remarks,
                Attachment = listDocument.FirstOrDefault()?.FilePath
            };
        }

        private logBADownTime pMappingLog(trxBADownTime request, vmBADownTime data)
        {
            return new logBADownTime()
            {
                //TrxBADownTimeID = request.ID,
                TrxBADownTimeID = (int)request.ID,
                StatusID = 2,
                Activity = "Create",
                Remarks = data.Remarks
           };
        }

        private logBADownTime pMappingLogApproval(vmApprovalBADT data)
        {
            string activity;
            if (data.StatusID == 2)
            {
                activity = "Submitted";
            }
            else if (data.StatusID == 3)
            {
                activity = "Received";
            }
            else
            {
                activity = "Rejected";
            }

            return new logBADownTime()
            {
                TrxBADownTimeID = data.ID,
                StatusID = data.StatusID,
                Activity = activity,
                Remarks = data.Remarks
            };
        }

        private logBADownTime pMappingLogApproval2(vmBADownTime data)
        {
            //string activity;
            //if (data.StatusID == 2)
            //{
            //    activity = "Submitted";
            //}
            //else if (data.StatusID == 3)
            //{
            //    activity = "Received";
            //}
            //else
            //{
            //    activity = "Rejected";
            //}

            return new logBADownTime()
            {
                TrxBADownTimeID = data.ID,
                StatusID = data.StatusID,
                Activity = "Submitted",
                Remarks = data.Remarks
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
    }
}
