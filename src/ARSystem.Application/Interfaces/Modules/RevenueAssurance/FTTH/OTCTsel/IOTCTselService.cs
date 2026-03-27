using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.FTTH.OTCTsel;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.OTCTsel
{
    public interface IOTCTselService
    {
        Task<IEnumerable<vwFTTHOTCTselHeader>> Summary(vmFTTHOTCTSel vmFTTHOTCTSel);
        Task<IEnumerable<vwFTTHOTCTselLog>> GetLog(vmGetLogByHeaderID vm);
        Task<byte[]> ExportExcel(vmFTTHOTCTSel vmFTTHOTCTSel);
    }
}