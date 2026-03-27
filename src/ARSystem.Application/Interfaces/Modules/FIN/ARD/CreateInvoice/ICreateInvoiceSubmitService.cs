using ARSystem.Application.DTOs.FIN.CreateInvoice;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.CreateInvoice
{
    public interface ICreateInvoiceSubmitService 
    {
        Task<trxInvoice> Submit(trxInvoiceDto data);
    }
}
