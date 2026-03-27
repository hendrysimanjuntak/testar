using ARSystem.Application.DTOs.Finance.ARD.Invoices.TaxInvoice;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Domain.Models.ViewModels.Invoices.TaxInvoice;
using System.IO;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.Invoices.TaxInvoice
{
    public interface ITaxInvoiceService
    {
        Task<ExcelProgressDto> GetColumnProgressAsync(vmTaxInvoice param);

        Task<vmTaxInvoice> Create(vmTaxInvoice param);
    }
}
