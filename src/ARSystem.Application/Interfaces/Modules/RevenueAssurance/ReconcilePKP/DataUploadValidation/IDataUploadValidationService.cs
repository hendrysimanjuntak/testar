using ARSystem.Application.DTOs.RevenueAssurance.Reconcile.DataUploadValidation;
using ARSystem.Domain.Models.Datatables;
using ARSystem.Domain.Models.ViewModels.ReconcilePKP.DataUploadValidation;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.ReconcilePKP.DataUploadValidation
{
	public interface IDataUploadValidationService
	{
        Task<ExcelProgressDto> GetColumnProgressAsync(vmDataUploadValidation param);

        Task<vmDataUploadValidation> Create(vmDataUploadValidation param);
    }
}
