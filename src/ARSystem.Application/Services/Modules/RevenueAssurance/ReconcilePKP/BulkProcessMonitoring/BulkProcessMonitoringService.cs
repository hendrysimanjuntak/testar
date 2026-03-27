using ARSystem.Application.DTOs.RAS.StopAccrue;
using ARSystem.Application.DTOs.RevenueAssurance.Reconcile.BulkProcessMonitoring;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.ReconcilePKP.BulkProcessMonitoringService;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Enums.RevenueAssurance.ReconcilePKP;
using ARSystem.Domain.Models;
using ARSystem.Domain.Models.ViewModels.ReconcilePKP.BulkProcessMonitoring;
using ARSystem.Infrastructure.Data;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Linq.Expressions;


namespace ARSystem.Application.Services.Modules.RevenueAssurance.ReconcilePKP.BulkProcessMonitoring
{
    public class BulkProcessMonitoringService(IUnitOfWorkFactory unitOfWorkFactory, IServiceProvider serviceProvider, IApplicationContext applicationContext
            , IvwRABulkTransactionValidationResultService vwValidationResultService) : IBulkProcessMonitoringService
    {
        private readonly CurrentUser _user = applicationContext.User;
        private readonly DateTime _dtNow = DateTime.Now;
        private readonly IvwRABulkTransactionValidationResultService _vwValidationResultService = vwValidationResultService;

        public async Task<List<vwRABulkTransactionValidationResult>> GetListValidationAsync(vmBulkProcessMonitoring param)
        {
            try
            {
                Expression<Func<vwRABulkTransactionValidationResult, bool>> customFilter = f => true;

                customFilter = _vwValidationResultService.CombineFiltersHelper(customFilter, f => f.ModuleID == (int)Module.ReconcilePkp_UploadDataCustomer)!;
                customFilter = _vwValidationResultService.CombineFiltersHelper(customFilter, f => f.trxHeaderID == param.trxBulkTransactionID)!;
                customFilter = _vwValidationResultService.CombineFiltersHelper(customFilter, f => f.trxReconcilePKPID == param.trxReconcilePKPID)!;

                var list = await _vwValidationResultService.GetListAsync(filter: customFilter, orderBy: o => o.OrderBy(o => o.ValidationID)).ConfigureAwait(false);
                var result = (List<vwRABulkTransactionValidationResult>?)list;
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<BulkProcessMonitoringDto>> Create(vmBulkProcessMonitoring param)
        {
            try
            {
                var parameters = new
                {
                    trxBulkTransactionID = param.trxBulkTransactionID,
                    UserID = _user.UserId,
                    vType = param.ProcessValidType
                };
                var result = serviceProvider.GetRequiredService<IBaseService<BulkProcessMonitoringDto>>().ExecuteStoredProcedureQuery<BulkProcessMonitoringDto>("dbo.uspRABulkTransactionReconcilePKP", parameters);
                return result.ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}

