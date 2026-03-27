using ARSystem.Application.Services.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Interfaces;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RAS.StopAccrue
{
    public interface IReactiveStopAccrueRequestService
    {
        Task<trxReactiveAccrue> SubmitRequest(vmReactiveStopAccrue data);
        //Task<trxReactiveAccrue> UpdateRequest(vmReactiveStopAccrue data);
        //Task<bool> ClearDraft(long trxStopAccrueID);
    }
}
