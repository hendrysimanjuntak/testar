using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.HTBGDBS03;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Linq.Expressions;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.Dashboard.FTTH
{
    public class MasterSOWService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IMasterSOWService
    {
        public async Task<IEnumerable<mstSOWTenant>> List(string? TenantType, string? TenantTypeCategory)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                List<mstSOWTenant> data = new();

                var mstSOWTenantService = serviceProvider.GetRequiredService<ImstSOWTenantService>();
                Expression<Func<mstSOWTenant, bool>>? customFilter = null;

                if (!string.IsNullOrWhiteSpace(TenantType))
                {
                    customFilter = mstSOWTenantService.CombineFiltersHelper(customFilter, f => f.TenantType == TenantType)!;
                }
                if (!string.IsNullOrWhiteSpace(TenantTypeCategory))
                {
                    customFilter = mstSOWTenantService.CombineFiltersHelper(customFilter, f => f.TenantTypeCategory == TenantTypeCategory)!;
                }

                data = (List<mstSOWTenant>)await mstSOWTenantService.GetListAsync(filter: customFilter);

                return data;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }
        public async Task<mstSOWTenant> Data(int Id)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                var mstSOWTenantService = serviceProvider.GetRequiredService<ImstSOWTenantService>();
                
                return (await mstSOWTenantService.GetByPKAsync(Id).ConfigureAwait(false));
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }
        public async Task<List<mstSOWTenant>> Edit(vmMasterSOW data)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
                await uow.BeginTransactionAsync().ConfigureAwait(false);

                var emp = await serviceProvider
                    .GetRequiredService<IMF_EMPLOYEEService>()
                    .GetListAsync(f => f.name == data.chief);

                var chiefDirectorate = emp.Select(x => x.DirectorateName).FirstOrDefault();

                var existingSingle = await serviceProvider
                    .GetRequiredService<ImstSOWTenantService>()
                    .GetByPKAsync(uow, data.id);

                existingSingle.TenantTypeCategory = data.tenantTypeCategory;
                existingSingle.TenantTypeChief = chiefDirectorate;
                existingSingle.Chief = data.chief;

                await serviceProvider
                    .GetRequiredService<ImstSOWTenantService>()
                    .UpdateAsync(uow, existingSingle)
                    .ConfigureAwait(false);

                var existingList = await serviceProvider
                    .GetRequiredService<ImstSOWTenantService>()
                    .GetListAsync(f => f.TenantTypeCategory == data.tenantTypeCategory && f.ID != data.id);

                foreach (var existing in existingList)
                {
                    existing.TenantTypeChief = chiefDirectorate;
                    existing.Chief = data.chief;

                    await serviceProvider
                        .GetRequiredService<ImstSOWTenantService>()
                        .UpdateAsync(uow, existing)
                        .ConfigureAwait(false);
                }

                await uow.SaveChangesAsync().ConfigureAwait(false);
                await uow.CommitAsync().ConfigureAwait(false);

                return existingList.ToList();
            }
            catch
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw;
            }
        }
    }
}
