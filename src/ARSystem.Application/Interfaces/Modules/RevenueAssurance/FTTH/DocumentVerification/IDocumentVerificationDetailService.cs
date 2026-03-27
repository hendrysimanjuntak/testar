using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FTTH.DocumentVerification;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.DocumentVerification
{
    public interface IDocumentVerificationDetailService
    {
        Task<IEnumerable<vwDocumentVerificationApprovalLog>> LogApproval(vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification);
        Task<IEnumerable<vwPRJFTTHWOUploadFile>> LogDocument(vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification);
        Task<bool> SubmitDetail(vmSubmitDocumentVerificationRequest vmSubmitDocumentVerificationRequest);
        Task<byte[]> ExportDetailExcel(vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification);
        Task<byte[]> ExportLogExcel(vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification);
        Task<byte[]> ExportDocumentExcel(vmFTTHDashboardSummaryDocumentVerification vmFTTHDashboardSummaryDocumentVerification);
    }
}