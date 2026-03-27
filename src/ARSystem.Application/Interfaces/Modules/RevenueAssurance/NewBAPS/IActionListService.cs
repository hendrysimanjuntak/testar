using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS
{
    public interface IActionListService
    {
        Task<List<vwARActionList>> GetNextStepList(int currentActivityID, int moduleID);
        //Task<List<vwARActionList>> GetStatusList(int currentActivityID, int moduleID);
    }
}
