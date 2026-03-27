using ARSystem.Application.DTOs.FIN.BAPSReceive;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceive
{
    public interface IBAPSReceiveSubmitService 
    {
        Task<List<trxBAPSReceive>> Submit(trxBAPSReceiveDto data);
    }
}
