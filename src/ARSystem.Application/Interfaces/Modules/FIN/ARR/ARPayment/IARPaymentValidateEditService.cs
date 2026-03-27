using ARSystem.Domain.Models.ViewModels.FIN.ARPayment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.FIN.ARR.ARPayment
{
    public interface IARPaymentValidateEditService
    {
        Task<vmARPaymentEdit> ValidateEdit(vmARPaymentEdit post);
    }
}
