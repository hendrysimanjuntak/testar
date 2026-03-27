using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.FIN.StopAccrue
{
    public class StopAccrueThresholdGridService : IStopAccrueThresholdGridService
    {
        public Task<IEnumerable<vwStopAccrueThreshold>> GetGrid(vwStopAccrueThreshold filter)
        {
            throw new NotImplementedException();
        }
    }
}
