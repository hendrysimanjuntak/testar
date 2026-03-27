using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.Interfaces.Modules.RAS.ApprovalException
{
    public interface IApprovalExceptionService
    {
        Task<trxApprovalException> SubmitApproval(trxApprovalException dataApproval);
    }
}
