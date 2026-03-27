using ARSystem.Application.DTOs.FIN.ARPayment;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARPayment
{
    public interface IARPaymentProgressReporter
    {
        void SetupCancellationHandler(CancellationToken cancellationToken, string redisKey);

        Task ReportProgress(
            IProgress<RealtimeProgressDto> realtimeProgress,
            string redisKey,
            int percent,
            string message,
            string status = "Running");

        Task ReportProgress(
            IProgress<RealtimeProgressDto> realtimeProgress,
            string redisKey,
            int percent,
            string message,
            string status,
            List<ARPaymentValidationRowDto> records);
    }
}