using ARSystem.Domain.Models.ViewModels.FTTH.OTCTsel;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.OTCTsel
{
    public interface IOTCTselCreateReconService
    {
        Task<vmFTTHOTCTSel> ParseOTCTselExcel(IFormFile file);
        Task<IEnumerable<vmFTTHOTCTselPreview>> PreviewSONumber(vmFTTHOTCTSel vm);
        Task<bool> SubmitOTCTsel(vmFTTHOTCTselSubmit vm);
        Task<byte[]> ExportExcel(vmFTTHOTCTSel vm);
        Task<byte[]> DownloadTemplate();
    }
}