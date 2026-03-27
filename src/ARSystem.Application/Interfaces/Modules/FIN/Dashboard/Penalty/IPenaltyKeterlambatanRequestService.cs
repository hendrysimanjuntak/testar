using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.PenaltyKeterlambatan;

namespace ARSystem.Application.Interfaces.Modules.FIN.Dashboard.Penalty
{
    public interface IPenaltyKeterlambatanRequestService
    {
        Task<trxFinArrFormulaPenalty> Create(vmPenaltyKeterlambatan dataPost);
        Task<trxFinArrFormulaPenalty> Update(vmPenaltyKeterlambatan dataPost);
    }
}
