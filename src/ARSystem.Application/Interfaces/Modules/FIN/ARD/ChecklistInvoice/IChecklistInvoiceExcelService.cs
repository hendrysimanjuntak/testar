using ARSystem.Domain.Models.Datatables.FIN.ChecklistInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.ChecklistInvoice
{
    public interface IChecklistInvoiceExcelService
    {
        Task<MemoryStream> ExportExcelCheclistInvoice(dtChecklistInvoice filter);
    }
}
