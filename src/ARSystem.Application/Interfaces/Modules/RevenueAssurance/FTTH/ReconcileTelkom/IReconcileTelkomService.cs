using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FTTH.ReconcileTelkom;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.ReconcileTelkom
{
    public interface IReconcileTelkomService
    {
        Task<IEnumerable<vwFTTHReconGrid>> Summary(vmReconTelkom vmReconTelkom);
        Task<IEnumerable<vwFTTHReconLog>> GetLog(vmReconTelkom vm);
        Task<byte[]> ExportExcel(vmReconTelkom vmReconTelkom);
        Task<bool> DeleteRecon(vmDeleteRecon vmDeleteRecon);
    }
}