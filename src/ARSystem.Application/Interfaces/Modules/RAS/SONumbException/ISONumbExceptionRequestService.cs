using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;

namespace ARSystem.Application.Interfaces.Modules.RAS.SONumbException
{
    public interface ISONumbExceptionRequestService
    {
        Task<trxSONumbException> SubmitRequest(vmSONumbException data);
    }
}
