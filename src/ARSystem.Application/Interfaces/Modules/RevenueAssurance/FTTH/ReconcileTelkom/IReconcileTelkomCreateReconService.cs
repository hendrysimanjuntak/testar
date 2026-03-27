using ARSystem.Domain.Models.ViewModels.FTTH.ReconcileTelkom;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.ReconcileTelkom
{
    public interface IReconcileTelkomCreateReconService
    {
        Task<List<vmFTTHReconTelkomPreview>> ParseReconExcel(IFormFile file);
        Task<List<vmFTTHReconTelkomPreview>> PreviewRecon(List<vmFTTHReconTelkomPreview> parsedData);
        Task<bool> SubmitRecon(vmFTTHReconTelkomSubmit vmFTTHReconTelkomSubmit);
        Task<bool> UpdateRecon(vmFTTHReconTelkomSubmit vmFTTHReconTelkomSubmit);
        Task<byte[]> ExportExcel(List<vmFTTHReconTelkomPreview> parsedData);
        Task<byte[]> DownloadTemplate();
    }
}