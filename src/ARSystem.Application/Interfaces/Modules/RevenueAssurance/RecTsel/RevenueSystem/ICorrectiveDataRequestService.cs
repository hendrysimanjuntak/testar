using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.BAPSValidationBulky;
using ARSystem.Domain.Models.ViewModels.DataCorrective;
using ARSystem.Domain.Models.ViewModels.PenaltyKeterlambatan;
using static ARSystem.Application.Services.Modules.RevenueAssurance.RecTsel.ReconcileInput.CorrectiveDataRequestService;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.RecTsel.RevenueSystem
{
    public interface ICorrectiveDataRequestService
    {
        Task<CorrectiveDataValidationResult> Validate(
            byte[] fileBytes,
            string originalFileName,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message, List<CorrectiveDataValidationRow> errors)> progress,
            CancellationToken cancellationToken,
            string referenceId);



        Task<bool> CreateBulky(
                 List<vmDataCorrective> posts,
                 BackgroundRunContext contextData,
                 IProgress<(int percent, string message)>? progress = null);


    }
}
