using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RAS.StopAccrue
{
    public interface IStopAccrueThresholdService
    {
        Task<mstStopAccrueThreshold> Create(mstStopAccrueThreshold dataPost);
        Task<mstStopAccrueThreshold> Update(mstStopAccrueThreshold dataPut);
        Task<mstStopAccrueThreshold> GetByUserDirectorate();

    }
}
