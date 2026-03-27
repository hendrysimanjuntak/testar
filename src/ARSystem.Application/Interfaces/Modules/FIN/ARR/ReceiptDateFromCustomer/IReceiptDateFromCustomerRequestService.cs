using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.ReceiptDateFromCustomer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ARSystem.Application.Services.Modules.FIN.ARR.ReceiptDateFromCustomer.ReceiptDateFromCustomerRequestService;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARR.ReceiptDateFromCustomer
{
    public interface IReceiptDateFromCustomerRequestService
    {
        Task<ReceiptValidationResult> Validate(
            byte[] fileBytes,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message, List<ReceiptValidationRow> errors)> progress,
            CancellationToken cancellationToken,
            string referenceId);

        Task SubmitValid(
            SubmitValidReceiptDateRequest request,
            BackgroundRunContext contextData,
            IProgress<(int percent, string message)> progress,
            CancellationToken token,
            string referenceId);
    }
}
