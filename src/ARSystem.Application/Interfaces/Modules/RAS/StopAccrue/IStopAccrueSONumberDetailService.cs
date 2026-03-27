using ARSystem.Application.DTOs.RAS.StopAccrue;

namespace ARSystem.Application.Interfaces.Modules.RAS.StopAccrue
{
    public interface IStopAccrueSONumberDetailService
    {
        Task<IEnumerable<StopAccrueSONumberDetailDTO>> GetList(int trxStopAccrueID);
    }
}
