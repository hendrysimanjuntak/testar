using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ARSystem.Application.Services.Modules.FIN.ARR.ARProcess.PICInternalService;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARR.ARProcess
{
    public interface IPICInternalService
    {
        Task<List<PICInternalDto>> GetPICInternalList();
    }
}
