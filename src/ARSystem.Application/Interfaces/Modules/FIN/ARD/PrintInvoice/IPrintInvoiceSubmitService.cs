using ARSystem.Application.DTOs.FIN.PrintInvoice;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.PrintInvoice
{
    public interface IPrintInvoiceSubmitService
    {
        Task<trxPrintInvoice> PrintInvoice(trxPrintInvoiceDto data);
        Task<List<trxPrintInvoiceCN>> CNInvoice(trxPrintInvoiceDto data);
    }
}
