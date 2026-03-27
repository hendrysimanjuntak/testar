using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem.Views;
using ARSystem.Domain.Models.ViewModels.FTTH.ReconcileTelkom;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.ReconcileTelkom
{
    public interface IReconcileTelkomDetailService
    {
        Task<IEnumerable<vwFTTHReconGridDetail>> DetailSummary(vmReconTelkom vmReconTelkom);
        Task<byte[]> ExportExcel(vmReconTelkom vmReconTelkom);
    }
}