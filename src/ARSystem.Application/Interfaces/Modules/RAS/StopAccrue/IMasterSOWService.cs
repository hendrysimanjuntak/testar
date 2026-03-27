using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;

namespace ARSystem.Application.Interfaces.Modules.RAS.StopAccrue
{
    public interface IMasterSOWService
    {
        Task<IEnumerable<mstSOWTenant>> List(string? TenantType, string? TenantTypeCategory);
        Task<mstSOWTenant> Data(int Id);
        Task<List<mstSOWTenant>> Edit(vmMasterSOW data);
    }
}
