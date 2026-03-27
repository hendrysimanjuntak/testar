using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.ChecklistInvoice;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARD.ChecklistInvoice
{
    public interface IChecklistInvoiceRequestService
    {
        Task<bool> SaveCNInvoiceBulky(
            vmChecklistInvoiceRequest post,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message)> progress);

        Task<bool> SaveCNInvoiceSingle(vmChecklistInvoiceRequest post);

        Task<bool> ApproveInvoiceBulky(
            vmChecklistInvoiceRequest post,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message)> progress);

        Task<bool> Submit(vmChecklistInvoiceSubmit post);
    }
}
