using ARSystem.Application.DTOs.FIN.ARPayment;
using ARSystem.Application.Services.Modules.FIN.ARR.ARPayment;
using ARSystem.Domain.Models;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARR.ARPayment
{
    public interface IARPaymentRowValidator
    {
        Task ValidateRows(
            DataTable table,
            BackgroundRunContext contextData,
            HashSet<string> duplicateInvoiceSet,
            HashSet<string> existingInvoiceSet,
            Dictionary<string, DocumentPaymentInfo> documentPaymentMap,
            ARPaymentValidationResultDto result,
            CancellationToken cancellationToken,
            IProgress<RealtimeProgressDto> realtimeProgress,
            string redisKey,
            int readExcelProgress,
            int collectInvoiceProgress,
            int dbCheckProgress,
            int rowValidateProgress);
    }
}