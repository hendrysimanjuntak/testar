using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;

namespace ARSystem.Application.Interfaces.Modules.RAS.StopAccrue
{
    public interface IStopAccrueRequestService 
    {
        Task<trxStopAccrue> SubmitRequest(vmStopAccrue data);
        Task<trxStopAccrue> UpdateRequest(vmStopAccrue data);
        Task<bool> ClearDraft(long trxStopAccrueID);
    }
}
