using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.FIN.Dashboard.Penalty;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.BADownTime;
using ARSystem.Domain.Models.ViewModels.PenaltyKeterlambatan;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.PenaltyKeterlambatan
{
    public class PenaltyKeterlambatanRequestService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext) : IPenaltyKeterlambatanRequestService
    {
        private readonly CurrentUser _user = applicationContext.User;
        public async Task<trxFinArrFormulaPenalty> Create(vmPenaltyKeterlambatan data)
        {
            var uow = unitOfWorkFactory.Create();
            //var uow = unitOfWorkFactory.Create("TBIGSYSDB01_TBGARSystem");
            var requestData = pMappingRequest(data);
            try
            {
                await uow.BeginTransactionAsync();
                await serviceProvider.GetRequiredService<ItrxFinArrFormulaPenaltyService>().AddAsync(uow, requestData);
                await uow.SaveChangesAsync();
                var taskLog = serviceProvider.GetRequiredService<IlogFinArrFormulaPenaltyService>().AddAsync(uow, pMappingLog(requestData, data));

                var taskCollection = new List<Task> {taskLog };
                await Task.WhenAll(taskCollection);
                await uow.CommitAsync();

                return requestData;
            }
            catch (Exception ex) 
            {
                await uow.RollbackAsync();
                throw ex;
            }
        }

        private trxFinArrFormulaPenalty pMappingRequest(vmPenaltyKeterlambatan data)
        {
            return new trxFinArrFormulaPenalty()
            {
                CompanyID = data.CompanyID,
                CustomerID = data.CustomerID,
                DueDate = data.DueDate,
                PenaltyType = data.PenaltyType,
                PercentageMaxPenalty = data.PercentageMaxPenalty / 100,
                Numerator = data.Numerator,
                Denominator = data.Denominator,
                Description = data.Description
            };
        }

        private async Task<trxFinArrFormulaPenalty> pMappingUpdate(IUnitOfWork uow, vmPenaltyKeterlambatan? dataPut)
        {
            if (dataPut == null) throw new ArgumentNullException(nameof(dataPut));
            var headerData = await serviceProvider.GetRequiredService<ItrxFinArrFormulaPenaltyService>().GetByPKAsync(uow, dataPut.ID);
            headerData.CompanyID = dataPut.CompanyID;
            headerData.CustomerID = dataPut.CustomerID;
            headerData.DueDate = dataPut.DueDate;
            headerData.PenaltyType = dataPut.PenaltyType;
            headerData.PercentageMaxPenalty = dataPut.PercentageMaxPenalty / 100;
            headerData.Numerator = dataPut.Numerator;
            headerData.Denominator = dataPut.Denominator;
            headerData.Description = dataPut.Description;
            return headerData;
        }

        private logFinArrFormulaPenalty pMappingLog(trxFinArrFormulaPenalty request, vmPenaltyKeterlambatan data)
        {
            return new logFinArrFormulaPenalty()
            {
                //TrxBADownTimeID = request.ID,
                trxFinArrFormulaPenaltyID = (int)request.ID,
                StatusID = 1,
                Activity = "Create"
           };
        }

        private logFinArrFormulaPenalty pMappingLogUpdate(vmPenaltyKeterlambatan data)
        {
            return new logFinArrFormulaPenalty()
            {
                trxFinArrFormulaPenaltyID = data.ID,
                Activity = "Update"
            };
        }

        public async Task<trxFinArrFormulaPenalty> Update(vmPenaltyKeterlambatan dataput)
        {
            //var uow = unitOfWorkFactory.Create("TBIGSYSDB01_TBGARSystem");
            var uow = unitOfWorkFactory.Create();
            await uow.BeginTransactionAsync().ConfigureAwait(false);

            var formulaService = serviceProvider.GetRequiredService<ItrxFinArrFormulaPenaltyService>(); //disini
            var updateFormula = await pMappingUpdate(uow, dataput);
            await formulaService.UpdateAsync(uow, updateFormula).ConfigureAwait(false);


            var taskLog = serviceProvider.GetRequiredService<IlogFinArrFormulaPenaltyService>().AddAsync(uow, pMappingLogUpdate(dataput));

            await uow.CommitAsync();
            return updateFormula;
        }

    }
}
