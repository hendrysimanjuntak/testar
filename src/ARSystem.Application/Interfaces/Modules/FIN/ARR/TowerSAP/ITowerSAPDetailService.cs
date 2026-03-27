using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARR.TowerSAP
{
    public interface ITowerSAPDetailService
    {
        Task<IEnumerable<vwTowerSAPDetail>> GetData(long ID);
    }
}
