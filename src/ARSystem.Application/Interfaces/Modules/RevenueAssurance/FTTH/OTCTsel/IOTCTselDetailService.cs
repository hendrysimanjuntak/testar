using ARSystem.Domain.Models.ViewModels.FTTH.OTCTsel;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.OTCTsel
{
    public interface IOTCTselDetailService
    {
        Task<IEnumerable<vmFTTHOTCTselPreview>> PreviewSONumber(vmFTTHOTCTSel vm);
        Task<bool> SaveDetail(vmFTTHOTCTselSubmit vm);
        Task<byte[]> ExportExcel(vmFTTHOTCTSel vmFTTHOTCTSel);
    }
}