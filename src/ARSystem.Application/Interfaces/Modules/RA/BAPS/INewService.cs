using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RA.BAPS
{
    public interface INewService
    {
        Task<IEnumerable<mstStopAccrueStatus>> GetStopAccrueStatusList();
    }
}
