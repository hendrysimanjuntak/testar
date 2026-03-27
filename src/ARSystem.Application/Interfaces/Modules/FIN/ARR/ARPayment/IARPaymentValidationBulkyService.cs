using ARSystem.Application.DTOs.FIN.ARPayment;
using ARSystem.Domain.Models;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARR.ARPayment
{
    public interface IARPaymentValidationBulkyService
    {
        Task<ARPaymentValidationResultDto> Validate(
            byte[] fileBytes,
            BackgroundRunContext contextData,
            IProgress<RealtimeProgressDto> realtimeProgress,
            CancellationToken cancellationToken,
            string referenceId);
    }
}
