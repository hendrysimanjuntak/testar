using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.ApprovalException;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.RAS.ApprovalException
{
    public class ApprovalExceptionDetailService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IApprovalExceptionDetailService
    {
        public async Task<IEnumerable<vwApprovalException>> GetData(int ID)
        {
            var header = serviceProvider.GetRequiredService<IvwApprovalExceptionService>();
            var result = await header.GetListAsync(f => f.ID == ID).ConfigureAwait(false);
            return result;
        }
        public async Task<IEnumerable<vwApprovalExceptionSONumbExceptionDetail>> GetSONumbExceptionDetail(int ID)
        {
            var detail = serviceProvider.GetRequiredService<IvwApprovalExceptionSONumbExceptionDetailService>();
            var result = await detail.GetListAsync(f => f.SONumbExceptionID == ID).ConfigureAwait(false);
            return result;
        }
    }
}
