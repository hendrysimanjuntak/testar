using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.FIN.SubmitOperator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARR.SubmitOperator
{
    public interface ISubmitOperatorRequestService
    {
        Task<bool> SubmitInvoiceBulky(
           vmSubmitOperatorRequest post,
           BackgroundRunContext contextData,
           IProgress<(int percent, string message)> progress);

        Task<bool> SubmitSingle(vmSubmitOperatorRequestSingle post);
    }
}
