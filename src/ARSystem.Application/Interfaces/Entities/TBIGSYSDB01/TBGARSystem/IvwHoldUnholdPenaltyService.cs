using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.PenaltyKeterlambatan;

namespace ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem
{
    public interface IvwHoldUnholdPenaltyService : IBaseService<vwHoldUnholdPenalty>
    {
        Task<List<trxFinArrHoldUnhold>> Create(vmHoldUnhold dataPost);
        Task<trxFinArrHoldUnhold> Update(vmHoldUnhold dataPost);
    }
}
