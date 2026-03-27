using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.ApprovalException;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.RAS.ApprovalException
{
    public class ApprovalExceptionService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IApprovalExceptionService
    {
        private readonly CurrentUser _user = applicationContext.User;
        private readonly DateTime _dtNow = DateTime.Now;
        public async Task<trxApprovalException> SubmitApproval(trxApprovalException data)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                await uow.BeginTransactionAsync();
                var sONumbException = await serviceProvider.GetRequiredService<ItrxSONumbExceptionService>().GetByPKAsync(uow, data.trxSONumbExceptionID);
                if(data.Decision == "Approve")
                {
                    sONumbException.StatusID = 4;
                }
                else
                {
                    sONumbException.StatusID = 3;
                }
                sONumbException.UpdatedDate = _dtNow;
                sONumbException.UpdatedBy = _user.UserId;
                await serviceProvider.GetRequiredService<ItrxSONumbExceptionService>().UpdateAsync(uow, sONumbException);
                var approvalException = pMappingApproval(data);
                await serviceProvider.GetRequiredService<ItrxApprovalExceptionService>().AddAsync(uow, approvalException);
                await uow.CommitAsync();

                return approvalException;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }

        #region Helper
        private trxApprovalException pMappingApproval(trxApprovalException data)
        {
            return new trxApprovalException
            {
                trxSONumbExceptionID = data.trxSONumbExceptionID,
                Decision = data.Decision,
                Remarks = data.Remarks,
                CreatedDate = _dtNow,
                CreatedBy = _user.UserId
            };
        }
        #endregion

    }
}
