using ARSystem.Application.DTOs.FIN.BAPSReceiveFTTH;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceiveFTTH
{
    public interface IBAPSReceiveFTTHSubmitService 
    {
        Task<List<trxBAPSReceiveFTTH>> Submit(trxBAPSReceiveFTTHDto data);
    }
}
