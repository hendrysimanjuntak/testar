using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FTTH.DocumentVerification;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.DocumentVerification
{
    public interface IDocumentVerificationService
    {
        Task<IEnumerable<stgHPVerification>> Summary(vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification);
        Task<IEnumerable<vmReadExcel>> ParseSoNumberExcel(IFormFile file);
        Task<bool> ApproveReject(vmFTTHDocumentVerificationStatus vmFTTHDocumentVerificationStatus);
        Task<byte[]> ExportSummaryExcel(vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification);
        Task<byte[]> DownloadTemplate();
    }
}