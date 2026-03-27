using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ARSystem.Application.Services.Modules.FIN.ARD.ChecklistInvoice.DocumentChecklistInvoiceService;


namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.ChecklistInvoice
{
    public interface IDocumentChecklistInvoiceService
    {
        Task<List<mstDocumentInvoice>> GetDocumentChecklistInvoice(string CustomerID);
        Task<List<DocumentChecklistHistoryDto>> GetDocumentChecklistHistory(long trxInvoiceHeaderID);
    }
}