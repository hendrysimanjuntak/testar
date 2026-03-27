using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.SONumbException;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.RAS.SONumbException
{
    public class SONumbExceptionRequestService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : ISONumbExceptionRequestService
    {
        private readonly CurrentUser _user = applicationContext.User;
        private readonly DateTime _dtNow = DateTime.Now;
        public async Task<trxSONumbException> SubmitRequest(vmSONumbException data)
        {
            var soNumbExceptionService = serviceProvider.GetRequiredService<ItrxSONumbExceptionService>();
            var soNumbExceptionDetailService = serviceProvider.GetRequiredService<ItrxSONumbExceptionDetailService>();
            var documentService = serviceProvider.GetRequiredService<ItrxARDocumentService>();

            var uow = unitOfWorkFactory.Create();
            var requestData = pMappingRequest(data);

            try
            {
                await uow.BeginTransactionAsync().ConfigureAwait(false);
                await soNumbExceptionService.AddAsync(uow, requestData).ConfigureAwait(false);
                await uow.SaveChangesAsync().ConfigureAwait(false);

                foreach (var item in data.SONumberList)
                {
                    item.SONumbExceptionID = requestData.ID;
                    item.CreatedDate = requestData.CreatedDate;
                    item.CreatedBy = requestData.CreatedBy;
                }
                await soNumbExceptionDetailService.BulkInsertOrUpdateAsync(uow, data.SONumberList, new[] { "SONumbExceptionID", "SONumber" }).ConfigureAwait(false);

                data.ID = requestData.ID;
                requestData.RequestNumber = await pGenerateRequestNumber(uow, requestData).ConfigureAwait(false);
                await soNumbExceptionService.UpdateAsync(uow, requestData).ConfigureAwait(false);

                var file = data.Attachment;
                string folderPath = HostingHelper.GetFolderPathByEnvironment("RAS", "StopAccrue");
                string fullFilePath = FileHelper.GenerateFilePath(folderPath, file.FileName);

                await FileHelper.SaveFileAsync(file, fullFilePath);

                string searchString = Path.DirectorySeparatorChar + "RAS" + Path.DirectorySeparatorChar;
                int areaIndex = fullFilePath.IndexOf(searchString, StringComparison.OrdinalIgnoreCase);
                string relativePath = fullFilePath.Substring(areaIndex).Replace("\\", "/");

                if (!relativePath.StartsWith("/"))
                {
                    relativePath = "/" + relativePath;
                }

                var document = new trxARDocument()
                {
                    trxID = data.ID.ToString(),
                    Modul = "SONumb Exception",
                    OriginalFileName = file.FileName,
                    FileName = Path.GetFileName(fullFilePath),
                    FilePath = relativePath
                };
                await documentService.AddAsync(uow, document);

                await uow.CommitAsync().ConfigureAwait(false);

                return requestData;
            }
            catch (Exception)
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw;
            }
        }
        #region Helper
        private async Task<string> pGenerateRequestNumber(IUnitOfWork uow, trxSONumbException requestData)
        {
            string num = requestData.ID.ToString().PadLeft(3, '0');
            return $"{num}/FP/Exc/{pMonthRomawi(DateTime.Now.Month)}/{DateTime.Now.ToString("yy")}/N";
        }
        private trxSONumbException pMappingRequest(vmSONumbException data)
        {
            var statusID = data.Action == "submit" ? 2 : 1;
            return new trxSONumbException()
            {
                StatusID = statusID,
                Remarks = data.Remarks,
                CreatedDate = _dtNow,
                CreatedBy = _user.UserId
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
