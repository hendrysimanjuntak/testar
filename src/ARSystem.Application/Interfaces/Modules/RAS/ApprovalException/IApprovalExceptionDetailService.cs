using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;

namespace ARSystem.Application.Interfaces.Modules.RAS.ApprovalException
{
    public interface IApprovalExceptionDetailService
    {
        Task<IEnumerable<vwApprovalException>> GetData(int ID);
        Task<IEnumerable<vwApprovalExceptionSONumbExceptionDetail>> GetSONumbExceptionDetail(int ID);
    }
}
