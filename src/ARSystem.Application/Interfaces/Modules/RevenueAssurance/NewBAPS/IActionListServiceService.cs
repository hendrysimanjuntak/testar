using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS
{
    public interface IActionListServiceService
    {
        public Task<dynamic> GetNextStepList(int CurrentStep, string CustomerID);
    }
}
