using ARSystem.Application.DTOs.FIN.TowerSAP;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARR.TowerSAP
{
    public interface ITowerSAPReOpenService
    {
        Task<trxTowerSAPReOpen> ReOpen(trxTowerSAPDto data);
    }
}
