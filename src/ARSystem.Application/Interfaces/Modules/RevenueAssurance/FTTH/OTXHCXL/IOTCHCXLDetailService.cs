using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FTTH.OTCHCXL;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.OTXHCXL
{
    public interface IOTCHCXLDetailService
    {
        Task<IEnumerable<vwRAFTTHOTCDetail>> DetailSummary(vmFTTHOTCHXCL vmFTTHOTCHXCL);
        Task<bool> SaveDetail(vmFTTHOTCHCXLSaveDetail vmFTTHOTCHCXLSaveDetail);
        Task<byte[]> ExportExcel(vmFTTHOTCHXCL vmFTTHOTCHXCL);
    }
}