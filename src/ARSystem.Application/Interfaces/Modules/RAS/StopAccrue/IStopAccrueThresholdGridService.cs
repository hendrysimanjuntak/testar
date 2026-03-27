using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RAS.StopAccrue
{
    public interface IStopAccrueThresholdGridService
    {
        Task<IEnumerable<vwStopAccrueThreshold>> GetGrid(vwStopAccrueThreshold filter);
    }
}
