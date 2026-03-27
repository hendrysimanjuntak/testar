using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.BADownTime;
using ARSystem.Domain.Models.ViewModels.PenaltyKeterlambatan;
using ARSystem.Infrastructure.Data;
using Azure;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem
{
    public class vwHoldUnholdPenaltyService(
    IUnitOfWorkFactory unitOfWorkFactory,
    IServiceProvider serviceProvider,
    IApplicationContext applicationContext
) : BaseService<vwHoldUnholdPenalty>(unitOfWorkFactory, serviceProvider, applicationContext), IvwHoldUnholdPenaltyService
    {

        public async Task<List<trxFinArrHoldUnhold>> Create(vmHoldUnhold data)
        {
            var uow = unitOfWorkFactory.Create();
            var createdRecords = new List<trxFinArrHoldUnhold>();
            var listDocument = new List<trxARDocument>();

            try
            {
                await uow.BeginTransactionAsync();

                foreach (var item in data.HoldUnholdList)
                {
                    item.Reason = data.Reason;
                    item.RequestType = data.RequestType;
                    item.AttachmentName = data.Attachment?.FileName;

                    var requestData = pMappingRequest(item);

                    // INSERT HEADER (masih ID = 0)
                    await serviceProvider
                        .GetRequiredService<ItrxFinArrHoldUnholdService>()
                        .AddAsync(uow, requestData);

                    // SAVE CHANGES → BARU ID TERISI
                    await uow.SaveChangesAsync();

                    // requestData.ID sekarang sudah bernilai ID hasil insert
                    createdRecords.Add(requestData);

                    // HANDLE ATTACHMENT
                    if (data.Attachment != null)
                    {
                        string folderPath = HostingHelper.GetFolderPathByEnvironment("ARD", "HoldUnhold");
                        var file = data.Attachment;

                        string fullFilePath = FileHelper.GenerateFilePath(folderPath, file.FileName);
                        await FileHelper.SaveFileAsync(file, fullFilePath);

                        string searchString = Path.DirectorySeparatorChar + "ARD" + Path.DirectorySeparatorChar;
                        int areaIndex = fullFilePath.IndexOf(searchString, StringComparison.OrdinalIgnoreCase);
                        string relativePath = fullFilePath.Substring(areaIndex).Replace("\\", "/");

                        if (!relativePath.StartsWith("/"))
                            relativePath = "/" + relativePath;

                        var document = new trxARDocument()
                        {
                            trxID = requestData.ID.ToString(),   // ✓ sekarang ID sudah benar
                            Modul = "Hold Unhold",
                            OriginalFileName = file.FileName,
                            FileName = Path.GetFileName(fullFilePath),
                            FilePath = relativePath
                        };

                        listDocument.Add(document);
                    }
                }

                // SIMPAN SEMUA DOKUMEN SEKALIGUS
                if (listDocument.Any())
                {
                    await serviceProvider.GetRequiredService<ItrxARDocumentService>()
                        .AddBulkAsync(uow, listDocument);
                }

                await uow.SaveChangesAsync();
                await uow.CommitAsync();

                return createdRecords;
            }
            catch
            {
                await uow.RollbackAsync();
                throw;
            }
        }

        private trxFinArrHoldUnhold pMappingRequest(vmHoldUnhold data)
        {
            return new trxFinArrHoldUnhold
            {
                InvNo = data.InvNo,
                InvNoPayment = data.InvNoPayment,
                StatusID = data.RequestType,
                RequestType = data.RequestType,
                PenaltyAmount = data.PenaltyAmount,
                Reason = data.Reason,
                CompanyID = data.CompanyID,
                CustomerID = data.CustomerID,
                PercentagePenaltyToDPP = data.PercentagePenaltyToDPP,
                IsActive = true,
                AttachmentName = data.AttachmentName
            };
        }



        public async Task<trxFinArrHoldUnhold> Update(vmHoldUnhold dataput)
        {
            var uow = unitOfWorkFactory.Create();
            //var uow = unitOfWorkFactory.Create("TBIGSYSDB01_TBGARSystem");
            await uow.BeginTransactionAsync().ConfigureAwait(false);

            var formulaService = serviceProvider.GetRequiredService<ItrxFinArrHoldUnholdService>();
            var updateFormula = await pMappingUpdate(uow, dataput);
            await formulaService.UpdateAsync(uow, updateFormula).ConfigureAwait(false);

            var taskLog = serviceProvider.GetRequiredService<IlogFinArrHoldUnholdService>().AddAsync(uow, pMappingLogUpdate(dataput));

            await uow.CommitAsync();
            return updateFormula;
        }

        private async Task<trxFinArrHoldUnhold> pMappingUpdate(IUnitOfWork uow, vmHoldUnhold? dataPut)
        {
            if (dataPut == null) throw new ArgumentNullException(nameof(dataPut));
            var headerData = await serviceProvider.GetRequiredService<ItrxFinArrHoldUnholdService>().GetByPKAsync(uow, dataPut.ID);
            //headerData.InvNo = dataPut.InvNo;
            //headerData.CompanyID = dataPut.CompanyID;
            //headerData.CustomerID = dataPut.CustomerID;
            headerData.Reason = dataPut.Reason;
            headerData.RequestType = dataPut.RequestType;
            headerData.StatusID = dataPut.StatusID;
            return headerData;
        }
        private logFinArrHoldUnhold pMappingLogUpdate(vmHoldUnhold data)
        {
            return new logFinArrHoldUnhold()
            {
                trxFinArrHoldUnholdID = data.ID,
                Activity = "Update",
                RequestType = data.RequestType,
                Remarks = data.Reason
            };
        }
    }
}
