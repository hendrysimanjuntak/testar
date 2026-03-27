using ARSystem.Domain.Models.Datatables.FIN.Invoices.TaxInvoice;
using ARSystem.Domain.Models.Datatables.RevenueAssurance.Recurring.BillingMonitoring;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.Invoices.TaxInvoice
{
    public interface ITaxInvoiceApprovalExcelService
    {
        Task<MemoryStream> ExportExcelAsync(dtTaxInvoice filter);
    }
}


