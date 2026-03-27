using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.ARProcess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARR.ARProcess
{
    public interface IARProcessRequestService
    {
        Task<bool> UploadReceiptBulky(
            vmARProcessRequestReceipt post,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message)> progress,
            byte[]? fileBytes,
            string? originalFileName);

        Task<bool> SubmitPICA(vmARProcessRequestPICA post);
    }
}
