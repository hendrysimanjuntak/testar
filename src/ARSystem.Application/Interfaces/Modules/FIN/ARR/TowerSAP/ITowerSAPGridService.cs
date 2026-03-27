using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FIN.TowerSAP;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARR.TowerSAP
{
    public interface ITowerSAPGridService
    {
        Task<IEnumerable<vwTowerSAP>> GetGrid(vmTowerSAP filter);
        //Task<IEnumerable<vwTowerSAP>> GetDataPrint(vmTowerSAP filter);
    }
}
