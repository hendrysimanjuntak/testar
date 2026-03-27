using ARSystem.Application.DTOs.Finance.ARD.Invoices.TaxInvoice;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Domain.Models.ViewModels.Invoices.TaxInvoice;
using System.IO;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.Invoices.TaxInvoice
{
    public interface ITaxInvoiceApprovalService
    {
        Task<vmTaxInvoiceEdit> Update(vmTaxInvoiceEdit param);
    }
}
