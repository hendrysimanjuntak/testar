using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.Interfaces.Modules.RAS.SONumbException
{
    public interface ISONumbExceptionGridRequestService
    {
        Task<IEnumerable<vwSONumbException>> GetList();
    }
}
