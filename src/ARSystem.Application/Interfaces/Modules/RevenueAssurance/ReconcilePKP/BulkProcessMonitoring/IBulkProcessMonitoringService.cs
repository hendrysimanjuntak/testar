using ARSystem.Application.DTOs.RevenueAssurance.Reconcile.BulkProcessMonitoring;
using ARSystem.Application.DTOs.RevenueAssurance.Reconcile.DataUploadValidation;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Domain.Models.ViewModels.ReconcilePKP.BulkProcessMonitoring;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.ReconcilePKP.BulkProcessMonitoringService
{
	public interface IBulkProcessMonitoringService
    {
        Task<List<vwRABulkTransactionValidationResult>> GetListValidationAsync(vmBulkProcessMonitoring param);

        Task<List<BulkProcessMonitoringDto>> Create(vmBulkProcessMonitoring param);
    }
}
