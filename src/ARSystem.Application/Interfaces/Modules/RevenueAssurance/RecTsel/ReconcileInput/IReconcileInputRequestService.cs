using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.ReconcileInput;
using static ARSystem.Application.Services.Modules.RevenueAssurance.RecTsel.ReconcileInput.ReconcileInputRequestService;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.RecTsel.ReconcileInput
{
    public interface IReconcileInputRequestService
    {
        //Task<trxBADownTime> Create(vmBADownTime dataPost);
        Task<vmEditReconcileInput> Update(vmEditReconcileInput dataPost);
        Task<vmEditReconcileInput> UpdateAmountBulky(vmEditReconcileInput dataPost);
        //Task<vmApprovalBADT> Approval(vmApprovalBADT dataPost);
        Task<ReconcileInputValidationResult> Validate(
            byte[] fileBytes,
            string originalFileName,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message, List<ReconcileInputValidationRow> errors)> progress,
            CancellationToken cancellationToken,
            string referenceId);
    }
}
