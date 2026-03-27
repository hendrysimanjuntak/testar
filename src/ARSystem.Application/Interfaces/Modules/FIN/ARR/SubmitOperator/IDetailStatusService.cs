using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ARSystem.Application.Services.Modules.FIN.ARR.SubmitOperator.DetailStatusService;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARR.SubmitOperator
{
    public interface IDetailStatusService
    {
        Task<List<StatusDto>> GetDetailStatus(int CurrentStatusID, string CustomerID);
    }
}
