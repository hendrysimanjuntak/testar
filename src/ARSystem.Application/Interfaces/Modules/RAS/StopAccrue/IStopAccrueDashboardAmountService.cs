using ARSystem.Application.DTOs.RAS.StopAccrue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RAS.StopAccrue
{
    public interface IStopAccrueDashboardAmountService
    {
        Task<IEnumerable<StopAccrueDashboardAmountDto>> GetByUserDirectorate();
        Task<IEnumerable<StopAccrueDashboardAmountDto>> GetByRequestorDirectorate(string userID);

	}
}
