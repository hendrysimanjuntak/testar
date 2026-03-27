using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RAS.StopAccrue;
using ARSystem.Application.Interfaces.Modules.RA.BAPS;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Application.Interfaces;
using ARSystem.Domain.Models;

namespace ARSystem.Application.Services.Modules.FIN.StopAccrue
{
    public class StopAccrueThresholdService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IStopAccrueThresholdService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public async Task<mstStopAccrueThreshold> GetByUserDirectorate()
        {
            var result = await serviceProvider.GetRequiredService<ImstStopAccrueThresholdService>().GetListAsync(filter: f => f.Directorate == _user.DirectorateCode && f.IsActive == true);
            return result.First();
        }
        public async Task<mstStopAccrueThreshold> Create(mstStopAccrueThreshold dataPost)
        {
            var uow = unitOfWorkFactory.Create();
            await uow.BeginTransactionAsync();
            try
            {
                var masterService = serviceProvider.GetRequiredService<ImstStopAccrueThresholdService>();
                if (dataPost.IsActive == true)
				{
					var masterList = await masterService.GetListAsync(filter: f => f.IsActive == true && f.Directorate == dataPost.Directorate && f.PeriodYear == dataPost.PeriodYear);
					if (masterList.Count() > 0)
					{
						foreach (var master in masterList)
						{
							master.IsActive = false;
						}
						await masterService.UpdateBulkAsync(uow, masterList);
					}
				}
				await masterService.AddAsync(uow, dataPost);
				await uow.CommitAsync();
				return dataPost;
			}
            catch (Exception)
            {
                await uow.RollbackAsync().ConfigureAwait(false);
                throw;
            }
            
        }
        public async Task<mstStopAccrueThreshold> Update(mstStopAccrueThreshold dataPut)
        {
            var uow = unitOfWorkFactory.Create();
            try
            {
				var masterService = serviceProvider.GetRequiredService<ImstStopAccrueThresholdService>();
				if (dataPut.IsActive == true)
				{
					var masterList = await masterService.GetListAsync(filter: f => f.IsActive == true && f.Directorate == dataPut.Directorate && f.PeriodYear == dataPut.PeriodYear);
					if (masterList.Count() > 0)
					{
						foreach (var master in masterList)
						{
							master.IsActive = false;
						}
						await masterService.UpdateBulkAsync(uow, masterList);
					}
				}
				var existingData = await pMappingThreshold(uow, dataPut);
				await masterService.UpdateAsync(uow, existingData);
				await uow.CommitAsync();
				return dataPut;
			}
            catch (Exception)
            {
				await uow.RollbackAsync().ConfigureAwait(false);
				throw;
            }
        }
        private async Task<mstStopAccrueThreshold> pMappingThreshold(IUnitOfWork uow, mstStopAccrueThreshold dataPut)
        {
            var existingData = await serviceProvider.GetRequiredService<ImstStopAccrueThresholdService>().GetByPKAsync(uow, dataPut.ID);
            existingData.Directorate = dataPut.Directorate;
            existingData.Amount = dataPut.Amount;
            existingData.PeriodYear = dataPut.PeriodYear;
            existingData.IsActive = dataPut.IsActive;
            return existingData;
        }
    }
}
