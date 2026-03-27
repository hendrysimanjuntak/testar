using ARSystem.Domain.Models.ViewModels.FTTH.OTCHCXL;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.FTTH.OTXHCXL
{
    public interface IOTCHCXLCreatePOService
    {
        Task<IEnumerable<vmFTTHOTCHXCLPreview>> ValidatePO(vmFTTHOTCHXCL vmFTTHOTCHXCL);
        Task<IEnumerable<vmFTTHOTCHXCLPreview>> ParseHomepassExcel(IFormFile file);
        Task<bool> SubmitPO(vmFTTHOTCHCXLSubmit vmFTTHOTCHCXLSubmit);
        Task<byte[]> ExportExcel(vmFTTHOTCHXCL vmFTTHOTCHXCL);
        Task<byte[]> DownloadTemplate();
    }
}