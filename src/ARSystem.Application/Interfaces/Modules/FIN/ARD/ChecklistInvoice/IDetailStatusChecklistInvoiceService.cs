using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ARSystem.Application.Services.Modules.FIN.ARD.ChecklistInvoice.DetailStatusChecklistInvoiceService;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.ChecklistInvoice
{
    public interface IDetailStatusChecklistInvoiceService
    {
        Task<List<StatusDto>> GetDetailStatus(int CurrentStatusID, string CustomerID);
    }
}
