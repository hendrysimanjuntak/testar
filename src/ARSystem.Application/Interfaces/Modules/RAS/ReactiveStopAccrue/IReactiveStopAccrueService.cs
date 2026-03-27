using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RAS.StopAccrue
{
    public interface IReactiveStopAccrueService
    {
        Task<List<vwReactiveStopAccrue>> GetList(List<string> SONumber);
    }
}
