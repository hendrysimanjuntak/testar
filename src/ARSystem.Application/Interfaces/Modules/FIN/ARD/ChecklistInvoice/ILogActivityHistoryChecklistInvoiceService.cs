using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ARSystem.Application.Services.Modules.FIN.ARD.ChecklistInvoice.LogActivityHistoryChecklistInvoiceService;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.ChecklistInvoice
{
    public interface ILogActivityHistoryChecklistInvoiceService
    {
        Task<List<ActivityHistoryChecklistInvoiceDto>> GetLogActivityHistory(long trxInvoiceHeaderID);
    }
}
