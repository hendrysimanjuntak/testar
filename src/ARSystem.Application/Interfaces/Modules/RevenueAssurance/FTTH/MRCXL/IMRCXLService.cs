using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FTTH.MRCXL;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.MRCXL
{
    public interface IMRCXLService
    {
        Task<IEnumerable<vwRAFTTHRTIData>> Summary(vmMRCXL vmMRCXL);
        Task<IEnumerable<vwRAFTTHRTIDataDetailHomepass>> HomepassDetail(vmMRCXL vmMRCXL);
        Task<byte[]> ExportExcel(vmMRCXL vmMRCXL);
        Task<byte[]> ExportExcelDetail(vmMRCXL vmMRCXL);
        Task<vmRecalculateMRCResult> Recalculate(vmRecalculateMRC vmRecalculateMRC);
    }
}