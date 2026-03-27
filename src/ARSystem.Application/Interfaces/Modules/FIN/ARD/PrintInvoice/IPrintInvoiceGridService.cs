using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FIN.PrintInvoice;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.PrintInvoice
{
    public interface IPrintInvoiceGridService
    {
        Task<IEnumerable<vwPrintInvoiceGrid>> GetGrid(vmPrintInvoiceGrid filter);
        Task<IEnumerable<vwPrintInvoiceGrid>> GetDataPrintInvoice(vmPrintInvoiceGrid filter);
    }
}
