using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using ARSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace ARSystem.Application.Services.Modules.FIN.StopAccrue
{
    public class StopAccrueSONumberUploadedService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider) : IStopAccrueSONumberUploadedValidateService
    {
        public async Task<IEnumerable<vmStopAccrueAmountPreview>> ValidateSONumber(int trxStopAccrueID)
        {
            var uow = unitOfWorkFactory.Create();

            try
            {
                var soNumbers = await serviceProvider
                    .GetRequiredService<ItrxStopAccrueSONumberUploadedService>()
                    .GetListAsync(f => f.TrxStopAccrueID == trxStopAccrueID);

                List<vmStopAccrueAmountPreview> listData = new List<vmStopAccrueAmountPreview>();

                foreach (var so in soNumbers)
                {
                    var data = new vmStopAccrueAmountPreview();

                    foreach (var targetProp in typeof(vmStopAccrueAmountPreview).GetProperties())
                    {
                        var sourceProp = so.GetType().GetProperty(targetProp.Name);
                        if (sourceProp != null && sourceProp.CanRead && targetProp.CanWrite)
                        {
                            var value = sourceProp.GetValue(so);

                            if (value != null && !targetProp.PropertyType.IsAssignableFrom(sourceProp.PropertyType))
                            {
                                try
                                {
                                    value = Convert.ChangeType(value, targetProp.PropertyType);
                                }
                                catch
                                {
                                    continue; 
                                }
                            }

                            targetProp.SetValue(data, value);
                        }
                    }

                    listData.Add(data);
                }

                var SONumbList = listData.Select(x => x.SONumber).ToList();

                var uploadedSONumber = await serviceProvider
                    .GetRequiredService<ItrxStopAccrueSONumberUploadedService>()
                    .GetListAsync(filter: f => SONumbList.Contains(f.SONumber))
                    .ConfigureAwait(false);

                if (uploadedSONumber.Any())
                {
                    var request = await serviceProvider
                        .GetRequiredService<ItrxStopAccrueService>()
                        .GetListAsync(filter: f => uploadedSONumber.Select(u => u.TrxStopAccrueID).Contains(f.ID))
                        .ConfigureAwait(false);

                    var requestNumberData = (from upload in uploadedSONumber
                                             join req in request on upload.TrxStopAccrueID equals req.ID
                                             select new { upload.SONumber, req.RequestNumber })
                                           .GroupBy(x => x.SONumber)
                                           .ToDictionary(
                                               g => g.Key,
                                               g => g.Select(x => x.RequestNumber).ToList()
                                           );

                    foreach (var item in listData)
                    {
                        if (requestNumberData.TryGetValue(item.SONumber, out var requestNumber))
                        {
                            var joined = string.Join(", ", requestNumber);
                            item.WarningMessage += $"SONumber already requested with Number : {joined}\n";
                        }
                    }
                }

                return listData;
            }
            catch (Exception ex)
            {
                await uow.RollbackAsync();
                throw;
            }
        }

    }
}
