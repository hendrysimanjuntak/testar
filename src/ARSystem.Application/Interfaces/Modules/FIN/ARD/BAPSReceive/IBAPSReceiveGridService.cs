using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FIN.BAPSReceive;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceive
{
    public interface IBAPSReceiveGridService
    {
        Task<IEnumerable<vmBAPSReceiveGrid>> GetListWithSO(vmBAPSReceiveGrid filter);
        Task<IEnumerable<vwBAPSReceive>> GetList(vmBAPSReceiveGrid filter);
        Task<IEnumerable<vwBAPSReceiveSONumberReceived>> GetListDetail(vmBAPSReceiveGrid filter);
    }
}
