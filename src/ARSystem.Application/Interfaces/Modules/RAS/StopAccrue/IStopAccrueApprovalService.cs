using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;

namespace ARSystem.Application.Interfaces.Modules.RAS.StopAccrue
{
    public interface IStopAccrueApprovalService
    {
        Task<trxStopAccrue> SubmitApprovalRequest(vmStopAccrueApproval data);
        Task<trxStopAccrue> SubmitApprovalPIC(vmStopAccrueApproval data);
        Task<trxStopAccrue> SubmitApprovalPanneling(vmStopAccrueApproval data);
    }
}
