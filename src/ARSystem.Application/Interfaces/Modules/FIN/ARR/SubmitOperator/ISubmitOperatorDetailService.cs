using ARSystem.Domain.Models.ViewModels.FIN.SubmitOperator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARR.SubmitOperator
{
    public interface ISubmitOperatorDetailService
    {
        Task<vmSubmitOperatorDetail> GetSubmitOperatorDetail(long trxInvoiceID);
    }
}
