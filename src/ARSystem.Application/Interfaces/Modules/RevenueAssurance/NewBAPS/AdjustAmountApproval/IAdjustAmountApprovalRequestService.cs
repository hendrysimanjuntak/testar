using ARSystem.Domain.Models.ViewModels.AdjustAmountApproval;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.AdjustAmountApproval
{
    public interface IAdjustAmountApprovalRequestService
    {
        Task<bool> Approve(vmListApprovalIds request);
        Task<bool> Reject(vmListApprovalIds request);
    }
}
