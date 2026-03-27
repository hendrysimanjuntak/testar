using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FIN.BAPSReceiveFTTH;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.BAPSReceiveFTTH
{
    public interface IBAPSReceiveFTTHGridService
    {
        Task<IEnumerable<vwBAPSReceiveFTTH>> GetList(vmBAPSReceiveFTTHGrid filter);
    }
}
