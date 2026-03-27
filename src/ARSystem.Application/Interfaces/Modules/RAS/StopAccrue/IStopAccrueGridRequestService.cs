using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RAS.StopAccrue
{
    public interface IStopAccrueGridRequestService
    {
        Task<IEnumerable<vwStopAccrue>> GetListByRoleAsync(int? StatusID, int? SubmissionTypeID, string? StartPeriod, string? EndPeriod);
        Task<IEnumerable<vwStopAccrue>> GetListApprovalByRoleAsync(int? StatusID, int? SubmissionTypeID);
    }
}
