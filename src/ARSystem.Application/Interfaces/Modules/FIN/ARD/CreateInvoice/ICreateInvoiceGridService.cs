using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FIN.CreateInvoice;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.CreateInvoice
{
    public interface ICreateInvoiceGridService
    {
        Task<IEnumerable<vwInvoiceSONumberList>> GetListSONumber(vmCreateInvoiceGrid filter);
    }
}
