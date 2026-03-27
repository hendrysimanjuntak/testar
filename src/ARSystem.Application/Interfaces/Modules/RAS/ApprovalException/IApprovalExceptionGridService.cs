using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.Interfaces.Modules.RAS.ApprovalException
{
    public interface IApprovalExceptionGridService
    {
        Task<IEnumerable<vwApprovalException>> GetList(string? Status, string? StartPeriod, string? EndPeriod);
    }
}
