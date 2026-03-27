using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.BADownTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.FIN.Dashboard.BADownTime
{
    public interface IBADownTimeRequestService
    {
        Task<trxBADownTime> Create(vmBADownTime dataPost);
        Task<vmBADownTime> Update(vmBADownTime dataPost);
        Task<vmApprovalBADT> Approval(vmApprovalBADT dataPost);

    }
}
